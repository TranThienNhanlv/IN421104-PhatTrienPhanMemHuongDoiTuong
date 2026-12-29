using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Patterns;

public interface IEventObserver
{
    void OnEventCreated(Event ev, Club club);
}

public class EmailNotifier(IMemberReader members, INotificationService email) : IEventObserver
{
    public void OnEventCreated(Event ev, Club club)
    {
        foreach (var member in members.GetByClub(club.Id))
            email.Send(member.Email, $"New event '{ev.Title}' at {club.Name}");
    }
}

public class LogNotifier(IAppLogger logger) : IEventObserver
{
    public void OnEventCreated(Event ev, Club club) =>
        logger.Info($"Event created: {ev.Title} ({club.Name})");
}
