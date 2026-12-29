namespace EduHub.Ch02.Notifications;

/// <summary>Factory duy nhất biết cách khởi tạo các kênh thông báo cụ thể (Email, SMS, Slack).</summary>
public class NotificationServiceFactory : INotificationServiceFactory
{
    /// <inheritdoc />
    public INotificationService Create(NotificationChannel channel) => channel switch
    {
        NotificationChannel.Email => new EmailNotificationService(),
        NotificationChannel.Sms => new SmsNotificationService(),
        NotificationChannel.Slack => new SlackNotificationService(),
        _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "Unsupported notification channel.")
    };
}
