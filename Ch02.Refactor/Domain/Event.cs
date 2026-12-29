namespace EduHub.Ch02.Domain;

/// <summary>Sự kiện của CLB, kèm danh sách đăng ký và check-in.</summary>
public class Event
{
    /// <summary>Mã định danh duy nhất của sự kiện.</summary>
    public Guid Id { get; set; }

    /// <summary>Khoá ngoại trỏ tới câu lạc bộ tổ chức sự kiện.</summary>
    public Guid ClubId { get; set; }

    /// <summary>Tiêu đề sự kiện.</summary>
    public required string Title { get; set; }

    /// <summary>Thời gian diễn ra sự kiện.</summary>
    public DateTime Date { get; set; }

    /// <summary>Tập hợp mã thành viên đã đăng ký sự kiện.</summary>
    public HashSet<Guid> RegisteredMemberIds { get; } = new();

    /// <summary>Tập hợp mã thành viên đã check-in thực tế.</summary>
    public HashSet<Guid> CheckedInMemberIds { get; } = new();

    /// <summary>Đăng ký tham dự sự kiện; trả về false nếu thành viên đã đăng ký trước đó.</summary>
    public bool Register(Guid memberId) => RegisteredMemberIds.Add(memberId);

    /// <summary>Điểm danh thành viên (chỉ hợp lệ khi đã đăng ký trước đó).</summary>
    /// <exception cref="InvalidOperationException">Ném ra khi thành viên chưa đăng ký sự kiện.</exception>
    public void CheckIn(Guid memberId)
    {
        if (!RegisteredMemberIds.Contains(memberId))
        {
            throw new InvalidOperationException("Member must register before checking in.");
        }

        CheckedInMemberIds.Add(memberId);
    }
}
