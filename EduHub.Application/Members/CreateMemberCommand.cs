using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Members;

/// <summary>Lệnh tạo mới một thành viên.</summary>
public record CreateMemberCommand(string StudentId, string Name, string Email);

/// <summary>Handler kiểm tra đầu vào, chặn trùng email, tạo và lưu thành viên mới.</summary>
public class CreateMemberCommandHandler
{
    private readonly IMemberRepository _repository;

    /// <summary>Khởi tạo handler với IMemberRepository được tiêm qua DI.</summary>
    public CreateMemberCommandHandler(IMemberRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Xác thực dữ liệu thành viên, kiểm tra trùng email và lưu vào kho.</summary>
    /// <exception cref="ArgumentException">Ném ra khi MSSV, tên trống hoặc email không hợp lệ.</exception>
    /// <exception cref="InvalidOperationException">Ném ra khi email đã tồn tại.</exception>
    public async Task<Member> HandleAsync(CreateMemberCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.StudentId))
        {
            throw new ArgumentException("Mã số sinh viên không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(command.Name))
        {
            throw new ArgumentException("Tên thành viên không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(command.Email) || !command.Email.Contains('@'))
        {
            throw new ArgumentException("Email không hợp lệ (phải chứa ký tự '@').");
        }

        var normalizedEmail = command.Email.Trim().ToLowerInvariant();
        var existing = await _repository.GetByEmailAsync(normalizedEmail, ct);
        if (existing is not null)
        {
            throw new InvalidOperationException($"Email '{normalizedEmail}' đã được đăng ký.");
        }

        var member = Member.Create(command.StudentId.Trim(), command.Name.Trim(), normalizedEmail);
        await _repository.AddAsync(member, ct);
        return member;
    }
}
