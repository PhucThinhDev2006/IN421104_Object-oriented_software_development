using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Members;

/// <summary>Truy vấn lấy toàn bộ danh sách thành viên.</summary>
public record GetMembersQuery;

/// <summary>Handler xử lý truy vấn lấy danh sách thành viên.</summary>
public class GetMembersQueryHandler
{
    private readonly IMemberRepository _repository;

    /// <summary>Khởi tạo handler với IMemberRepository được tiêm qua DI.</summary>
    public GetMembersQueryHandler(IMemberRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Lấy danh sách thành viên từ kho dữ liệu.</summary>
    public Task<IEnumerable<Member>> HandleAsync(GetMembersQuery query, CancellationToken ct = default)
        => _repository.GetAllAsync(ct);
}
