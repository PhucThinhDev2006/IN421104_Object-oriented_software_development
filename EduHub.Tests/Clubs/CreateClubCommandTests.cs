using System.ComponentModel.DataAnnotations;
using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests.Clubs;

public class CreateClubCommandTests
{
    [Fact]
    public async Task CreateClub_WithValidName_SavesAndReturnsClub()
    {
        // Arrange
        var repo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(repo.Object);
        var command = new CreateClubCommand("  CLB Lập trình  ", "Sinh hoạt thuật toán");

        // Act
        var club = await handler.HandleAsync(command);

        // Assert
        Assert.Equal("CLB Lập trình", club.Name);
        Assert.Equal("Sinh hoạt thuật toán", club.Description);
        repo.Verify(r => r.AddAsync(club, default), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateClub_WhenNameEmpty_ThrowsValidationException(string name)
    {
        // Arrange
        var repo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(repo.Object);
        var command = new CreateClubCommand(name, "Mô tả");

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() => handler.HandleAsync(command));
        repo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Never);
    }
}
