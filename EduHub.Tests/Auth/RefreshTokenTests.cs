using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Tests.Support;
using Moq;
using Xunit;

namespace EduHub.Tests.Auth;

public class RefreshTokenTests
{
    private static (LoginCommandHandler Login, RefreshCommandHandler Refresh, InMemoryRefreshTokenStore Store, ManualClock Clock)
        CreateSut()
    {
        var account = TestAccounts.Member();
        var clock = new ManualClock(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));
        var store = new InMemoryRefreshTokenStore();

        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(r => r.FindByEmailAsync(account.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);
        accounts.Setup(r => r.FindByIdAsync(account.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(true);

        var tokens = new Mock<ITokenService>();
        tokens.SetupGet(t => t.ExpiresInSeconds).Returns(3600);
        tokens.SetupGet(t => t.RefreshTokenDays).Returns(7);
        tokens.Setup(t => t.GenerateAccessToken(account)).Returns("jwt-token");

        var login = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock);
        var refresh = new RefreshCommandHandler(accounts.Object, tokens.Object, store, clock);
        return (login, refresh, store, clock);
    }

    [Fact]
    public async Task Refresh_WithValidToken_ReturnsNewPairAndRevokesOld()
    {
        // Arrange
        var (login, refresh, store, _) = CreateSut();
        var first = await login.HandleAsync(new LoginCommand("an@eduhub.local", "Member@123"));
        var oldHash = RefreshTokens.Hash(first.RefreshToken);

        // Act
        var second = await refresh.HandleAsync(new RefreshCommand(first.RefreshToken));

        // Assert
        Assert.NotEqual(first.RefreshToken, second.RefreshToken);
        Assert.True(store.Tokens.First(t => t.TokenHash == oldHash).IsRevoked);
    }

    [Fact]
    public async Task Refresh_ReusingOldToken_RevokesWholeSession()
    {
        // Arrange
        var (login, refresh, _, _) = CreateSut();
        var first = await login.HandleAsync(new LoginCommand("an@eduhub.local", "Member@123"));
        var second = await refresh.HandleAsync(new RefreshCommand(first.RefreshToken));

        // Act & Assert: dùng lại token cũ A -> 401 và thu hồi luôn B
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => refresh.HandleAsync(new RefreshCommand(first.RefreshToken)));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => refresh.HandleAsync(new RefreshCommand(second.RefreshToken)));
    }

    [Fact]
    public async Task Refresh_AfterExpiry_IsRejected()
    {
        // Arrange
        var (login, refresh, _, clock) = CreateSut();
        var first = await login.HandleAsync(new LoginCommand("an@eduhub.local", "Member@123"));
        clock.Advance(TimeSpan.FromDays(8));

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => refresh.HandleAsync(new RefreshCommand(first.RefreshToken)));
    }
}
