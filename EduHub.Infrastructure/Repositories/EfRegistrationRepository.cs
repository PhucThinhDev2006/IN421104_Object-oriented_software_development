using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Repositories;

/// <summary>Repository EF Core cho phiếu đăng ký sự kiện.</summary>
public class EfRegistrationRepository(EduHubDbContext db) : IRegistrationRepository
{
    private const string CancelledStatus = "Cancelled";

    /// <inheritdoc />
    public Task<bool> MemberExistsAsync(Guid memberId, CancellationToken ct = default)
        => db.Members.AnyAsync(m => m.Id == memberId, ct);

    /// <inheritdoc />
    public Task<int> CountActiveByEventIdAsync(Guid eventId, CancellationToken ct = default)
        => db.Registrations.CountAsync(
            r => r.EventId == eventId && r.Status != CancelledStatus, ct);

    /// <inheritdoc />
    public Task<bool> ExistsAsync(Guid memberId, Guid eventId, CancellationToken ct = default)
        => db.Registrations.AnyAsync(
            r => r.MemberId == memberId && r.EventId == eventId, ct);

    /// <inheritdoc />
    public Task<Registration?> GetAsync(Guid eventId, Guid registrationId, CancellationToken ct = default)
        => db.Registrations.FirstOrDefaultAsync(
            r => r.Id == registrationId && r.EventId == eventId, ct);

    /// <inheritdoc />
    public async Task<IReadOnlyList<RegistrationWithMember>> GetByEventAsync(
        Guid eventId, CancellationToken ct = default)
    {
        var query =
            from r in db.Registrations.AsNoTracking()
            join m in db.Members.AsNoTracking() on r.MemberId equals m.Id
            where r.EventId == eventId
            orderby r.RegisteredAt
            select new RegistrationWithMember(r, m);

        return await query.ToListAsync(ct);
    }

    /// <inheritdoc />
    public void Add(Registration registration) => db.Registrations.Add(registration);
}
