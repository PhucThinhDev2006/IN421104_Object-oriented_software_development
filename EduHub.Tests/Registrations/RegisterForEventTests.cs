using EduHub.Application.Common;
using EduHub.Application.Registrations;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Registrations;

/// <summary>Kiểm thử RegisterForEventCommandHandler bằng Moq theo mẫu Arrange-Act-Assert.</summary>
public class RegisterForEventTests
{
    private static Event CreateSampleEvent(int capacity = 10)
        => Event.Create("Hackathon", Guid.NewGuid(), DateTime.UtcNow.AddDays(7), capacity);

    [Fact]
    public async Task Register_Valid_AddsAndSavesOnce()
    {
        // Arrange
        var ev = CreateSampleEvent(capacity: 2);
        var memberId = Guid.NewGuid();
        var events = new Mock<IEventRepository>();
        var registrations = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        events.Setup(e => e.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        registrations.Setup(r => r.MemberExistsAsync(memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        registrations.Setup(r => r.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(1);
        uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var handler = new RegisterForEventCommandHandler(
            events.Object, registrations.Object, uow.Object, NullLogger<RegisterForEventCommandHandler>.Instance);

        // Act
        var dto = await handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id));

        // Assert
        Assert.Equal(ev.Id, dto.EventId);
        Assert.Equal(memberId, dto.MemberId);
        registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Once);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_UnknownEvent_ThrowsNotFound()
    {
        // Arrange
        var eventId = Guid.NewGuid();
        var memberId = Guid.NewGuid();
        var events = new Mock<IEventRepository>();
        var registrations = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        events.Setup(e => e.GetByIdAsync(eventId, It.IsAny<CancellationToken>())).ReturnsAsync((Event?)null);

        var handler = new RegisterForEventCommandHandler(
            events.Object, registrations.Object, uow.Object, NullLogger<RegisterForEventCommandHandler>.Instance);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => handler.HandleAsync(new RegisterForEventCommand(memberId, eventId)));
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsConflict()
    {
        // Arrange
        var ev = CreateSampleEvent(capacity: 2);
        var memberId = Guid.NewGuid();
        var events = new Mock<IEventRepository>();
        var registrations = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        events.Setup(e => e.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        registrations.Setup(r => r.MemberExistsAsync(memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var handler = new RegisterForEventCommandHandler(
            events.Object, registrations.Object, uow.Object, NullLogger<RegisterForEventCommandHandler>.Instance);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_WhenFull_ThrowsBusinessRule()
    {
        // Arrange
        var ev = CreateSampleEvent(capacity: 2);
        var memberId = Guid.NewGuid();
        var events = new Mock<IEventRepository>();
        var registrations = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        events.Setup(e => e.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        registrations.Setup(r => r.MemberExistsAsync(memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        registrations.Setup(r => r.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(2);

        var handler = new RegisterForEventCommandHandler(
            events.Object, registrations.Object, uow.Object, NullLogger<RegisterForEventCommandHandler>.Instance);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(
            () => handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
