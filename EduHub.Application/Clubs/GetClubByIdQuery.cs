using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

/// <summary>Truy vấn lấy thông tin một câu lạc bộ theo mã định danh.</summary>
public record GetClubByIdQuery(Guid Id);

/// <summary>Handler xử lý truy vấn lấy câu lạc bộ theo Id.</summary>
public class GetClubByIdQueryHandler
{
    private readonly IClubRepository _repository;

    /// <summary>Khởi tạo handler với IClubRepository được tiêm qua DI.</summary>
    public GetClubByIdQueryHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Trả về câu lạc bộ theo Id, hoặc null nếu không tồn tại.</summary>
    public Task<Club?> HandleAsync(GetClubByIdQuery query, CancellationToken ct = default)
        => _repository.GetByIdAsync(query.Id, ct);
}
