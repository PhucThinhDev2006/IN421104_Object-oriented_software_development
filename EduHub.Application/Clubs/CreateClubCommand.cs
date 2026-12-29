using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

/// <summary>Lệnh tạo mới một câu lạc bộ.</summary>
public record CreateClubCommand(string Name, string Description);

/// <summary>Handler kiểm tra đầu vào, tạo và lưu câu lạc bộ mới.</summary>
public class CreateClubCommandHandler
{
    private const int MaxNameLength = 50;
    private readonly IClubRepository _repository;

    /// <summary>Khởi tạo handler với IClubRepository được tiêm qua DI.</summary>
    public CreateClubCommandHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Xác thực tên CLB, tạo entity qua Domain factory và lưu vào repository.</summary>
    /// <exception cref="ArgumentException">Ném ra khi tên rỗng hoặc vượt quá 50 ký tự.</exception>
    public async Task<Club> HandleAsync(CreateClubCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.Name))
        {
            throw new ArgumentException("Tên câu lạc bộ không được để trống.");
        }

        var trimmedName = command.Name.Trim();
        if (trimmedName.Length > MaxNameLength)
        {
            throw new ArgumentException($"Tên câu lạc bộ không được dài quá {MaxNameLength} ký tự.");
        }

        var club = Club.Create(trimmedName, command.Description?.Trim() ?? string.Empty);
        await _repository.AddAsync(club, ct);
        return club;
    }
}
