using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

/// <summary>Lệnh xóa một câu lạc bộ theo mã định danh.</summary>
public record DeleteClubCommand(Guid Id);

/// <summary>Handler xử lý lệnh xóa câu lạc bộ.</summary>
public class DeleteClubCommandHandler
{
    private readonly IClubRepository _repository;

    /// <summary>Khởi tạo handler với IClubRepository được tiêm qua DI.</summary>
    public DeleteClubCommandHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Xóa câu lạc bộ (ném KeyNotFoundException nếu không tồn tại).</summary>
    public Task HandleAsync(DeleteClubCommand command, CancellationToken ct = default)
        => _repository.DeleteAsync(command.Id, ct);
}
