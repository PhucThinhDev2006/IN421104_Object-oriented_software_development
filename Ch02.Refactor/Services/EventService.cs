using EduHub.Ch02.Domain;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

/// <summary>Điều phối các nghiệp vụ tạo sự kiện, đăng ký, điểm danh và phát tín hiệu Observer.</summary>
public class EventService
{
    private readonly IClubRepository _clubs;
    private readonly IEventRepository _events;
    private readonly List<IEventObserver> _observers = new();

    /// <summary>Khởi tạo EventService với các repository cần thiết (DIP).</summary>
    public EventService(IClubRepository clubs, IEventRepository events)
    {
        ArgumentNullException.ThrowIfNull(clubs);
        ArgumentNullException.ThrowIfNull(events);

        _clubs = clubs;
        _events = events;
    }

    /// <summary>Đăng ký một observer lắng nghe sự kiện mới.</summary>
    public void Subscribe(IEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    /// <summary>Hủy đăng ký một observer.</summary>
    public void Unsubscribe(IEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        _observers.Remove(observer);
    }

    /// <summary>Tạo mới sự kiện thuộc CLB và báo cho mọi observer đã đăng ký.</summary>
    /// <exception cref="InvalidOperationException">Ném ra khi không tìm thấy CLB.</exception>
    public Event CreateEvent(Guid clubId, string title, DateTime date)
    {
        var club = _clubs.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found.");

        var ev = new Event
        {
            Id = Guid.NewGuid(),
            ClubId = club.Id,
            Title = title,
            Date = date
        };

        _events.Add(ev);

        // Duyệt trên bản sao để an toàn nếu observer tự gọi Unsubscribe trong lúc nhận tin.
        foreach (var observer in _observers.ToList())
        {
            observer.OnEventCreated(ev, club);
        }

        return ev;
    }

    /// <summary>Đăng ký thành viên tham dự sự kiện (giao luật chống trùng cho Domain).</summary>
    /// <exception cref="InvalidOperationException">Ném ra khi không tìm thấy sự kiện.</exception>
    public bool Register(Guid eventId, Guid memberId)
    {
        var ev = _events.GetById(eventId)
            ?? throw new InvalidOperationException("Event not found.");

        return ev.Register(memberId);
    }

    /// <summary>Điểm danh thành viên cho sự kiện (giao luật kiểm tra cho Domain).</summary>
    /// <exception cref="InvalidOperationException">Ném ra khi không tìm thấy sự kiện hoặc chưa đăng ký.</exception>
    public void CheckIn(Guid eventId, Guid memberId)
    {
        var ev = _events.GetById(eventId)
            ?? throw new InvalidOperationException("Event not found.");

        ev.CheckIn(memberId);
    }
}
