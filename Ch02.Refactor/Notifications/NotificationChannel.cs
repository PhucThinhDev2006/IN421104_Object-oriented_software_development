namespace EduHub.Ch02.Notifications;

/// <summary>Các kênh gửi thông báo được hỗ trợ.</summary>
public enum NotificationChannel
{
    /// <summary>Gửi qua thư điện tử.</summary>
    Email,

    /// <summary>Gửi qua tin nhắn SMS.</summary>
    Sms,

    /// <summary>Gửi qua Slack.</summary>
    Slack
}
