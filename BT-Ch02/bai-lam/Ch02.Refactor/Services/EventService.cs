using EduHub.Ch02.Domain;
using EduHub.Ch02.Patterns;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

public interface IEventService
{
    void Subscribe(IEventObserver observer);
    void Unsubscribe(IEventObserver observer);
    Event CreateEvent(Guid clubId, string title, DateTime date);
}

public interface IEventAttendance
{
    bool Register(Guid eventId, Guid memberId);
    void CheckIn(Guid eventId, Guid memberId);
}

/// <summary>Subject của Observer: không biết ai nghe và họ làm gì.</summary>
public class EventService(IClubReader clubs, IEventRepository events) : IEventService, IEventAttendance
{
    private readonly List<IEventObserver> _observers = new();

    public void Subscribe(IEventObserver observer) => _observers.Add(observer);
    public void Unsubscribe(IEventObserver observer) => _observers.Remove(observer);

    public Event CreateEvent(Guid clubId, string title, DateTime date)
    {
        var club = clubs.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found");

        var ev = new Event { Id = Guid.NewGuid(), ClubId = clubId, Title = title, Date = date };
        events.Add(ev);

        foreach (var observer in _observers.ToList())
            observer.OnEventCreated(ev, club);

        return ev;
    }

    public bool Register(Guid eventId, Guid memberId) => Find(eventId).Register(memberId);
    public void CheckIn(Guid eventId, Guid memberId) => Find(eventId).CheckIn(memberId);

    private Event Find(Guid id) =>
        events.GetById(id) ?? throw new InvalidOperationException("Event not found");
}
