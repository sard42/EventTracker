using EventTrackerService.Models;

namespace EventTrackerService.Services;

public class EventService : IEventService
{
    private static IDictionary<Guid, Event> EventById => _eventById;
    private static readonly Dictionary<Guid, Event> _eventById = [];


    #region IEventService

    public Guid CreateEvent(Event @event)
    {
        var eventId = Guid.NewGuid();
        @event.Id = eventId;

        EventById[@event.Id] = @event;

        return eventId;
    }

    public IReadOnlyCollection<Event> GetEventList() => [.. EventById.Values];

    public Event? GetEvent(Guid id)
    {
        return EventById.TryGetValue(id, out var targetEvent) ? targetEvent : null;
    }

    public void UpdateEvent(Event @event)
    {
        if (!EventById.TryGetValue(@event.Id, out var targetEvent))
        {
            throw new InvalidOperationException("Мероприятие не найдено.");
        }

        targetEvent.Title = @event.Title;
        targetEvent.Description = @event.Description;
        targetEvent.StartAt = @event.StartAt;
        targetEvent.EndAt = @event.EndAt;
    }

    public bool DeleteEvent(Guid id)
    {
        return EventById.Remove(id);
    }

    #endregion
}
