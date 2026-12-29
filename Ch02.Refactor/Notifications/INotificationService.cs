namespace EduHub.Ch02.Notifications;

/// <summary>Hợp đồng gửi thông báo tới người nhận.</summary>
public interface INotificationService
{
    /// <summary>Gửi một thông điệp đến địa chỉ người nhận.</summary>
    void Send(string to, string message);
}
