namespace EduHub.Ch02.Domain;

/// <summary>Câu lạc bộ. Quy tắc nghiệp vụ nằm tại lớp Domain thay vì ClubManager.</summary>
public class Club
{
    /// <summary>Số thành viên tối đa của một câu lạc bộ.</summary>
    public const int MaxMembers = 50;

    /// <summary>Độ dài tối đa của tên câu lạc bộ.</summary>
    public const int MaxNameLength = 100;

    /// <summary>Mã định danh duy nhất của câu lạc bộ.</summary>
    public Guid Id { get; set; }

    /// <summary>Tên câu lạc bộ.</summary>
    public required string Name { get; set; }

    /// <summary>Mô tả ngắn về hoạt động của câu lạc bộ.</summary>
    public required string Description { get; set; }

    /// <summary>Tạo mới câu lạc bộ sau khi kiểm tra tên hợp lệ.</summary>
    /// <exception cref="ArgumentException">Ném ra khi tên rỗng hoặc vượt quá độ dài tối đa.</exception>
    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Club name is required.", nameof(name));
        }

        var trimmedName = name.Trim();
        if (trimmedName.Length > MaxNameLength)
        {
            throw new ArgumentException(
                $"Club name must not exceed {MaxNameLength} characters.", nameof(name));
        }

        return new Club
        {
            Id = Guid.NewGuid(),
            Name = trimmedName,
            Description = description?.Trim() ?? string.Empty
        };
    }

    /// <summary>Kiểm tra câu lạc bộ còn chỗ cho thành viên mới hay không.</summary>
    public bool HasRoom(int currentMemberCount) => currentMemberCount < MaxMembers;
}
