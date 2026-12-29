using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

/// <summary>Truy vấn lấy toàn bộ danh sách câu lạc bộ.</summary>
public record GetClubsQuery;

/// <summary>Handler xử lý truy vấn lấy danh sách câu lạc bộ.</summary>
public class GetClubsQueryHandler
{
    private readonly IClubRepository _repository;

    /// <summary>Khởi tạo handler với IClubRepository được tiêm qua DI.</summary>
    public GetClubsQueryHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Lấy danh sách câu lạc bộ từ kho dữ liệu.</summary>
    public Task<IEnumerable<Club>> HandleAsync(GetClubsQuery query, CancellationToken ct = default)
        => _repository.GetAllAsync(ct);
}
