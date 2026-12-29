using EduHub.Application.Common;
using EduHub.Application.Dtos;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduHub.Application.Registrations;

public record RegisterForEventCommand(Guid MemberId, Guid EventId);

/// <summary>Xử lý đăng ký sự kiện theo đúng thứ tự: 404 → 404 → 409 → 400 → 201.</summary>
public class RegisterForEventCommandHandler(
    IEventRepository events,
    IRegistrationRepository registrations,
    IUnitOfWork uow,
    ILogger<RegisterForEventCommandHandler> logger)
{
    public async Task<RegistrationDto> HandleAsync(
        RegisterForEventCommand command, CancellationToken ct = default)
    {
        // 1. Sự kiện tồn tại (404)
        var ev = await events.GetByIdAsync(command.EventId, ct)
            ?? throw new NotFoundException("Sự kiện không tồn tại.");

        // 2. Thành viên tồn tại (404)
        if (!await registrations.MemberExistsAsync(command.MemberId, ct))
        {
            throw new NotFoundException("Thành viên không tồn tại.");
        }

        // 3. Chưa từng đăng ký sự kiện này (409)
        if (await registrations.ExistsAsync(command.MemberId, command.EventId, ct))
        {
            throw new ConflictException("Thành viên đã đăng ký sự kiện này.");
        }

        // 4. Sự kiện còn chỗ trống (400)
        var activeCount = await registrations.CountActiveByEventIdAsync(command.EventId, ct);
        if (ev.IsFull(activeCount))
        {
            logger.LogWarning(
                "Sự kiện {EventId} đã đầy ({Count}/{Capacity}), từ chối {MemberId}",
                ev.Id, activeCount, ev.Capacity, command.MemberId);

            throw new BusinessRuleException("Sự kiện đã đạt giới hạn.");
        }

        var registration = Registration.Create(command.MemberId, command.EventId);
        registrations.Add(registration);
        await uow.SaveChangesAsync(ct);

        logger.LogInformation(
            "Thành viên {MemberId} đăng ký sự kiện {EventId} (Registration {RegistrationId})",
            command.MemberId, command.EventId, registration.Id);

        return registration.ToDto();
    }
}
