namespace EduHub.Ch02.Notifications;

/// <summary>Nhà máy tạo dịch vụ gửi thông báo theo kênh yêu cầu.</summary>
public interface INotificationServiceFactory
{
    /// <summary>Trả về bản cài đặt INotificationService tương ứng với kênh truyền vào.</summary>
    INotificationService Create(NotificationChannel channel);
}
