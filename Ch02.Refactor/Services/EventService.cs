using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

/// <summary>Điều phối các nghiệp vụ tạo sự kiện, đăng ký và điểm danh.</summary>
public class EventService
{
    private readonly IClubRepository _clubs;
    private readonly IEventRepository _events;
    private readonly IAppLogger _logger;

    /// <summary>Khởi tạo EventService với các phụ thuộc truyền qua constructor (DIP).</summary>
    public EventService(
        IClubRepository clubs,
        IEventRepository events,
        IAppLogger logger)
    {
        ArgumentNullException.ThrowIfNull(clubs);
        ArgumentNullException.ThrowIfNull(events);
        ArgumentNullException.ThrowIfNull(logger);

        _clubs = clubs;
        _events = events;
        _logger = logger;
    }

    /// <summary>Tạo mới một sự kiện thuộc CLB.</summary>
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
        _logger.Info($"Event created: '{ev.Title}' ({club.Name})");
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
