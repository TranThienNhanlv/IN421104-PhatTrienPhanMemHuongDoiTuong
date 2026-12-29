using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Patterns;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

namespace Ch02.Refactor.Tests;

public class PatternTests
{
    private class FakeLogger : IAppLogger
    {
        public List<string> Messages { get; } = new();
        public void Info(string message) => Messages.Add(message);
    }

    private class FakeObserver : IEventObserver
    {
        public int Calls { get; private set; }
        public void OnEventCreated(Event ev, Club club) => Calls++;
    }

    [Fact]
    public void Factory_Create_Sms_ReturnsSmsService()
    {
        // Arrange
        var factory = new NotificationServiceFactory();

        // Act
        var service = factory.Create(NotificationChannel.Sms);

        // Assert
        Assert.IsType<SmsNotificationService>(service);
    }

    [Fact]
    public void Decorator_Add_LogsAndForwards()
    {
        // Arrange
        var inner = new InMemoryClubRepository();
        var logger = new FakeLogger();
        var repo = new LoggingClubRepository(inner, logger);

        // Act
        repo.Add(Club.Create("Tech Club", "mô tả"));

        // Assert
        Assert.Single(inner.GetAll());
        Assert.Single(logger.Messages);
    }

    [Fact]
    public void Strategy_Csv_RendersHeaderAndRow()
    {
        // Arrange
        var strategy = new CsvReportStrategy();

        // Act
        var csv = strategy.Render(new List<ClubStat> { new("Tech Club", 2) });

        // Assert
        Assert.Equal($"Club,Members{Environment.NewLine}\"Tech Club\",2", csv);
    }

    [Fact]
    public void Observer_CreateEvent_NotifiesSubscriber()
    {
        // Arrange
        var clubs = new InMemoryClubRepository();
        var club = Club.Create("Tech Club", "mô tả");
        clubs.Add(club);
        var service = new EventService(clubs, new InMemoryEventRepository());
        var observer = new FakeObserver();
        service.Subscribe(observer);

        // Act
        service.CreateEvent(club.Id, "Workshop", new DateTime(2026, 11, 20));

        // Assert
        Assert.Equal(1, observer.Calls);
    }
}
