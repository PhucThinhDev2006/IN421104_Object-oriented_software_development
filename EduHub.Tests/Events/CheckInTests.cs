using EduHub.Domain.Entities;

namespace EduHub.Tests.Events;

public class CheckInTests
{
    [Fact]
    public void Verify_FirstTime_SetsIsVerifiedTrue()
    {
        // Arrange
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
        var now = new DateTime(2026, 12, 29, 8, 0, 0, DateTimeKind.Utc);

        // Act
        checkIn.Verify(now);

        // Assert
        Assert.True(checkIn.IsVerified);
        Assert.Equal(now, checkIn.CheckedInAt);
    }

    [Fact]
    public void Verify_SecondTime_ThrowsInvalidOperation()
    {
        // Arrange
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
        var now = new DateTime(2026, 12, 29, 8, 0, 0, DateTimeKind.Utc);
        checkIn.Verify(now);

        // Act
        var act = () => checkIn.Verify(now.AddMinutes(5));

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
}
