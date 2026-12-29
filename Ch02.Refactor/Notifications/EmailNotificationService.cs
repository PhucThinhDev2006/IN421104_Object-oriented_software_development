namespace EduHub.Ch02.Notifications;

/// <summary>Gửi thông báo qua kênh Email.</summary>
public class EmailNotificationService : INotificationService
{
    /// <inheritdoc />
    public void Send(string to, string message) => Console.WriteLine($"[EMAIL] to {to}: {message}");
}
