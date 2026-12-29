namespace EduHub.Ch01.Domain;

/// <summary>Câu lạc bộ sinh viên.</summary>
public class Club
{
    private readonly List<Member> _members = new();

    /// <summary>Mã định danh duy nhất của câu lạc bộ.</summary>
    public Guid Id { get; private set; }

    /// <summary>Tên câu lạc bộ.</summary>
    public string Name { get; private set; }

    /// <summary>Mô tả ngắn gọn về hoạt động của câu lạc bộ.</summary>
    public string Description { get; private set; }

    /// <summary>Thời điểm tạo câu lạc bộ (UTC).</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Danh sách thành viên chỉ đọc (muốn thêm phải gọi AddMember).</summary>
    public IReadOnlyList<Member> Members => _members.AsReadOnly();

    private Club(string name, string description)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>Tạo mới một câu lạc bộ hợp lệ sau khi kiểm tra tên.</summary>
    /// <exception cref="ArgumentException">Ném ra khi tên câu lạc bộ để trống.</exception>
    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Tên câu lạc bộ không được để trống.", nameof(name));
        }

        return new Club(
            name.Trim(),
            description?.Trim() ?? string.Empty);
    }

    /// <summary>Thêm một thành viên vào câu lạc bộ (chặn null và chặn trùng Id).</summary>
    /// <exception cref="ArgumentNullException">Ném ra khi thành viên là null.</exception>
    /// <exception cref="InvalidOperationException">Ném ra khi thành viên đã có trong CLB.</exception>
    public void AddMember(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);

        if (_members.Any(m => m.Id == member.Id))
        {
            throw new InvalidOperationException($"{member} đã là thành viên của CLB {Name}.");
        }

        _members.Add(member);
    }

    /// <summary>Trả về tổng số thành viên hiện có trong câu lạc bộ.</summary>
    public int MemberCount() => _members.Count;
}
