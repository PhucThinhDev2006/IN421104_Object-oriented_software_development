namespace EduHub.Ch01.Domain;

/// <summary>Sự kiện do câu lạc bộ tổ chức.</summary>
public class Event
{
    /// <summary>Mã định danh duy nhất của sự kiện.</summary>
    public Guid Id { get; private set; }

    /// <summary>Khoá ngoại trỏ tới câu lạc bộ tổ chức sự kiện.</summary>
    public Guid ClubId { get; private set; }

    /// <summary>Tiêu đề sự kiện.</summary>
    public string Title { get; private set; }

    /// <summary>Ngày giờ diễn ra sự kiện.</summary>
    public DateTime Date { get; private set; }

    /// <summary>Số lượng người tham gia tối đa.</summary>
    public int Capacity { get; private set; }

    /// <summary>Cho biết sự kiện tổ chức trực tuyến hay trực tiếp.</summary>
    public bool IsOnline { get; private set; }

    private Event(Guid clubId, string title, DateTime date, int capacity, bool isOnline)
    {
        Id = Guid.NewGuid();
        ClubId = clubId;
        Title = title;
        Date = date;
        Capacity = capacity;
        IsOnline = isOnline;
    }

    /// <summary>Tạo mới một sự kiện hợp lệ sau khi kiểm tra tiêu đề và sức chứa.</summary>
    /// <exception cref="ArgumentException">Ném ra khi tiêu đề sự kiện để trống.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Ném ra khi sức chứa nhỏ hơn hoặc bằng 0.</exception>
    public static Event Create(
        Guid clubId,
        string title,
        DateTime date,
        int capacity,
        bool isOnline = false)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Tiêu đề sự kiện không được để trống.", nameof(title));
        }

        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Sức chứa phải lớn hơn 0.");
        }

        return new Event(
            clubId,
            title.Trim(),
            date,
            capacity,
            isOnline);
    }

    /// <summary>Kiểm tra sự kiện còn chỗ trống hay không.</summary>
    public bool HasCapacity(int registeredCount) => registeredCount < Capacity;
}
