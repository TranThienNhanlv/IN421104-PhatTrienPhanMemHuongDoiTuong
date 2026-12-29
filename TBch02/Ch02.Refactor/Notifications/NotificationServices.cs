namespace EduHub.Ch02.Notifications;

public interface INotificationService
{
    void Send(string to, string message);
}

public class EmailNotificationService : INotificationService
{
    public void Send(string to, string message) => Console.WriteLine($"[EMAIL] to {to}: {message}");
}

public class SmsNotificationService : INotificationService
{
    public void Send(string to, string message) => Console.WriteLine($"[SMS] to {to}: {message}");
}

public class SlackNotificationService : INotificationService
{
    public void Send(string to, string message) => Console.WriteLine($"[SLACK] to {to}: {message}");
}
