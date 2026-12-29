using EduHub.Application.Events;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests.Events;

public class CreateEventCommandTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IClubRepository> _clubs = new();
    private readonly Club _club = Club.Create("Tech Club", "CLB Công nghệ");

    public CreateEventCommandTests()
        => _clubs.Setup(c => c.GetByIdAsync(_club.Id, default)).ReturnsAsync(_club);

    private CreateEventCommandHandler Handler() => new(_events.Object, _clubs.Object);

    [Fact]
    public async Task CreateEvent_WithValidData_ReturnsEvent()
    {
        // Arrange
        var startTime = DateTime.UtcNow.AddDays(7);
        var command = new CreateEventCommand(_club.Id, "Workshop Docker", 50, startTime);

        // Act
        var ev = await Handler().HandleAsync(command);

        // Assert
        Assert.Equal("Workshop Docker", ev.Name);
        Assert.Equal(_club.Id, ev.ClubId);
        Assert.Equal(50, ev.Capacity);
        _events.Verify(e => e.AddAsync(ev, default), Times.Once);
    }

    [Fact]
    public async Task CreateEvent_WithNegativeCapacity_ThrowsException()
    {
        // Arrange
        var command = new CreateEventCommand(_club.Id, "Workshop Docker", -5, DateTime.UtcNow.AddDays(7));

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => Handler().HandleAsync(command));
        _events.Verify(e => e.AddAsync(It.IsAny<Event>(), default), Times.Never);
    }

    [Fact]
    public async Task CreateEvent_WhenClubNotFound_ThrowsKeyNotFound()
    {
        // Arrange
        var missingClubId = Guid.NewGuid();
        _clubs.Setup(c => c.GetByIdAsync(missingClubId, default)).ReturnsAsync((Club?)null);
        var command = new CreateEventCommand(missingClubId, "Workshop Docker", 50, DateTime.UtcNow.AddDays(7));

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Handler().HandleAsync(command));
        _events.Verify(e => e.AddAsync(It.IsAny<Event>(), default), Times.Never);
    }
}
