namespace EduHub.Ch01.Domain;

/// <summary>Thành viên sinh viên của câu lạc bộ.</summary>
public class Member
{
    /// <summary>Mã định danh duy nhất của thành viên.</summary>
    public Guid Id { get; private set; }

    /// <summary>Họ và tên thành viên.</summary>
    public string Name { get; private set; }

    /// <summary>Địa chỉ email liên hệ (đã chuẩn hóa chữ thường).</summary>
    public string Email { get; private set; }

    /// <summary>Mã số sinh viên.</summary>
    public string StudentCode { get; private set; }

    /// <summary>Thời điểm tham gia hệ thống (UTC).</summary>
    public DateTime JoinedAt { get; private set; }

    private Member(string name, string email, string studentCode)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        StudentCode = studentCode;
        JoinedAt = DateTime.UtcNow;
    }

    /// <summary>Tạo mới một thành viên hợp lệ sau khi kiểm tra dữ liệu đầu vào.</summary>
    /// <exception cref="ArgumentException">Ném ra khi tên, mã SV trống hoặc email không chứa '@'.</exception>
    public static Member Create(string name, string email, string studentCode)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Tên thành viên không được để trống.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new ArgumentException("Email không hợp lệ (phải chứa ký tự '@').", nameof(email));
        }

        if (string.IsNullOrWhiteSpace(studentCode))
        {
            throw new ArgumentException("Mã số sinh viên không được để trống.", nameof(studentCode));
        }

        return new Member(
            name.Trim(),
            email.Trim().ToLowerInvariant(),
            studentCode.Trim());
    }

    /// <summary>Cho biết thành viên hiện có đang hoạt động hay không.</summary>
    public bool IsActive() => true;

    /// <summary>Hiển thị thông tin ngắn gọn của thành viên.</summary>
    public override string ToString() => $"{Name} ({StudentCode})";
}
