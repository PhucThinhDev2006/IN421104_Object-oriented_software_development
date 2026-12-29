using EduHub.Domain.Interfaces;

namespace EduHub.Application.Members;

/// <summary>Lệnh xóa một thành viên theo mã định danh.</summary>
public record DeleteMemberCommand(Guid Id);

/// <summary>Handler xử lý lệnh xóa thành viên.</summary>
public class DeleteMemberCommandHandler
{
    private readonly IMemberRepository _repository;

    /// <summary>Khởi tạo handler với IMemberRepository được tiêm qua DI.</summary>
    public DeleteMemberCommandHandler(IMemberRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Xóa thành viên (ném KeyNotFoundException nếu không tồn tại).</summary>
    public Task HandleAsync(DeleteMemberCommand command, CancellationToken ct = default)
        => _repository.DeleteAsync(command.Id, ct);
}
