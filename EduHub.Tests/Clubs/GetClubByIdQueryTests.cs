using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests.Clubs;

/// <summary>Kiểm thử GetClubByIdQueryHandler bằng Moq theo mẫu Arrange-Act-Assert.</summary>
public class GetClubByIdQueryTests
{
    [Fact]
    public async Task GetClubById_WhenIdExists_ReturnsCorrectClub()
    {
        // Arrange
        var club = Club.Create("Tech Club", "Câu lạc bộ công nghệ");
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(club.Id, default))
                .ReturnsAsync(club);
        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.HandleAsync(new GetClubByIdQuery(club.Id));

        // Assert
        Assert.NotNull(result);
        Assert.Equal(club.Id, result!.Id);
        Assert.Equal("Tech Club", result.Name);
        mockRepo.Verify(r => r.GetByIdAsync(club.Id, default), Times.Once);
    }

    [Fact]
    public async Task GetClubById_WhenIdDoesNotExist_ReturnsNull()
    {
        // Arrange
        var missingId = Guid.NewGuid();
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(missingId, default))
                .ReturnsAsync((Club?)null);
        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.HandleAsync(new GetClubByIdQuery(missingId));

        // Assert
        Assert.Null(result);
        mockRepo.Verify(r => r.GetByIdAsync(missingId, default), Times.Once);
    }
}
