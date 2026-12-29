using EduHub.Domain.Abstractions;
using EduHub.Infrastructure.Persistence;

namespace EduHub.Infrastructure.Repositories;

/// <summary>Che DbContext sau giao diện IUnitOfWork để lớp Application không phụ thuộc EF Core.</summary>
public class EfUnitOfWork(EduHubDbContext db) : IUnitOfWork
{
    /// <inheritdoc />
    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => db.SaveChangesAsync(ct);
}
