using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Members;

/// <summary>Truy vấn lấy thông tin một thành viên theo mã định danh.</summary>
public record GetMemberByIdQuery(Guid Id);

/// <summary>Handler xử lý truy vấn lấy thành viên theo Id.</summary>
public class GetMemberByIdQueryHandler
{
    private readonly IMemberRepository _repository;

    /// <summary>Khởi tạo handler với IMemberRepository được tiêm qua DI.</summary>
    public GetMemberByIdQueryHandler(IMemberRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Trả về thành viên theo Id, hoặc null nếu không tồn tại.</summary>
    public Task<Member?> HandleAsync(GetMemberByIdQuery query, CancellationToken ct = default)
        => _repository.GetByIdAsync(query.Id, ct);
}
