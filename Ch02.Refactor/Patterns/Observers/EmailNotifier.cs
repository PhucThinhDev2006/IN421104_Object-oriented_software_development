using EduHub.Ch02.Domain;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Patterns.Observers;

/// <summary>Observer gửi email thông báo sự kiện mới cho toàn bộ thành viên CLB.</summary>
public class EmailNotifier : IEventObserver
{
    private readonly IMemberRepository _members;
    private readonly INotificationService _notifier;

    /// <summary>Khởi tạo EmailNotifier với repository thành viên và dịch vụ gửi thông báo.</summary>
    public EmailNotifier(IMemberRepository members, INotificationService notifier)
    {
        ArgumentNullException.ThrowIfNull(members);
        ArgumentNullException.ThrowIfNull(notifier);

        _members = members;
        _notifier = notifier;
    }

    /// <inheritdoc />
    public void OnEventCreated(Event ev, Club club)
    {
        foreach (var member in _members.GetByClub(club.Id))
        {
            _notifier.Send(
                member.Email,
                $"New event '{ev.Title}' at {club.Name} on {ev.Date:dd/MM/yyyy}");
        }
    }
}
