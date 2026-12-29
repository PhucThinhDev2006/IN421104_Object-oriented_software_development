namespace EduHub.Ch02.Notifications;

/// <summary>Gửi thông báo qua kênh Slack.</summary>
public class SlackNotificationService : INotificationService
{
    /// <inheritdoc />
    public void Send(string to, string message) => Console.WriteLine($"[SLACK] to {to}: {message}");
}
