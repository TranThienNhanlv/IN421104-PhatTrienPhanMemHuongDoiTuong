namespace EduHub.Ch02.Notifications;

public enum NotificationChannel { Email, Sms, Slack }

public interface INotificationServiceFactory
{
    INotificationService Create(NotificationChannel channel);
}

/// <summary>Factory: nơi duy nhất quyết định tạo lớp thông báo nào.</summary>
public class NotificationServiceFactory : INotificationServiceFactory
{
    public INotificationService Create(NotificationChannel channel) => channel switch
    {
        NotificationChannel.Email => new EmailNotificationService(),
        NotificationChannel.Sms => new SmsNotificationService(),
        NotificationChannel.Slack => new SlackNotificationService(),
        _ => throw new ArgumentOutOfRangeException(nameof(channel))
    };
}
