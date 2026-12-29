using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Infrastructure.Auth;
using EduHub.Tests.Support;
using Moq;
using Xunit;

namespace EduHub.Tests.Auth;

public class LoginCommandTests
{
    private static readonly DateTimeOffset Now = new(2026, 10, 12, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Login_WithCorrectPassword_ReturnsToken()
    {
        // Arrange
        var account = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(r => r.FindByEmailAsync(account.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify("Member@123", account.PasswordHash)).Returns(true);

        var tokens = new Mock<ITokenService>();
        tokens.SetupGet(t => t.ExpiresInSeconds).Returns(3600);
        tokens.SetupGet(t => t.RefreshTokenDays).Returns(7);
        tokens.Setup(t => t.GenerateAccessToken(account)).Returns("jwt-token");

        var store = new InMemoryRefreshTokenStore();
        var handler = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, new ManualClock(Now));

        // Act
        var result = await handler.HandleAsync(new LoginCommand(account.Email, "Member@123"));

        // Assert
        Assert.False(string.IsNullOrEmpty(result.AccessToken));
        Assert.False(string.IsNullOrEmpty(result.RefreshToken));
        Assert.Equal("jwt-token", result.AccessToken);
        Assert.Single(store.Tokens);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ThrowsUnauthorized()
    {
        // Arrange
        var account = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(r => r.FindByEmailAsync(account.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify(It.IsAny<string>(), account.PasswordHash)).Returns(false);

        var tokens = new Mock<ITokenService>();
        var store = new InMemoryRefreshTokenStore();
        var handler = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, new ManualClock(Now));

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.HandleAsync(new LoginCommand(account.Email, "wrong-password")));
        Assert.Empty(store.Tokens);
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        // Arrange
        var hasher = new Argon2PasswordHasher();

        // Act
        var hash1 = hasher.Hash("Strong@123");
        var hash2 = hasher.Hash("Strong@123");

        // Assert
        Assert.NotEqual(hash1, hash2); // salt ngẫu nhiên mỗi lần Hash
        Assert.True(hasher.Verify("Strong@123", hash1));
        Assert.False(hasher.Verify("Wrong@123", hash1));
        Assert.False(hasher.Verify("Strong@123", "abc")); // sai định dạng trả false
    }
}
