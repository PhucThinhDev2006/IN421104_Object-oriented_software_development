namespace EduHub.Ch02.Notifications;

/// <summary>Gửi thông báo qua kênh SMS.</summary>
public class SmsNotificationService : INotificationService
{
    /// <inheritdoc />
    public void Send(string to, string message) => Console.WriteLine($"[SMS] to {to}: {message}");
}
