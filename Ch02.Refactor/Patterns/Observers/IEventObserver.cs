using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Patterns.Observers;

/// <summary>Observer nhận thông báo khi một sự kiện mới được tạo.</summary>
public interface IEventObserver
{
    /// <summary>Được gọi tự động ngay sau khi một sự kiện mới được lưu.</summary>
    void OnEventCreated(Event ev, Club club);
}
