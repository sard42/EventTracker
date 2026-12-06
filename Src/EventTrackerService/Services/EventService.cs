using EventTrackerService.Models;

namespace EventTrackerService.Services;

/// <summary>
/// Сервис мероприятий.
/// </summary>
public class EventService : IEventService
{
    private static IDictionary<Guid, Event> EventById => _eventById;
    private static readonly Dictionary<Guid, Event> _eventById = [];


    #region IEventService

    /// <summary>
    /// Создаёт мероприятие.
    /// </summary>
    /// <param name="event">Сведения о мероприятии.</param>
    /// <returns>Идентификатор мероприятия.</returns>
    public Guid CreateEvent(Event @event)
    {
        var eventId = Guid.NewGuid();
        @event.Id = eventId;

        EventById[@event.Id] = @event;

        return eventId;
    }

    /// <summary>
    /// Возвращает список сведений о всех мероприятиях.
    /// </summary>
    /// <returns>Список всех мероприятий.</returns>
    public IReadOnlyCollection<Event> GetEvents() => [.. EventById.Values];

    /// <summary>
    /// Возвращает сведения о мероприятии.
    /// </summary>
    /// <param name="id">Идентификатор мероприятия.</param>
    /// <returns>Сведения о мероприятии или <code>null</code> когда мероприятие не найдено.</returns>
    public Event? GetEvent(Guid id)
    {
        return EventById.TryGetValue(id, out var targetEvent) ? targetEvent : null;
    }

    /// <summary>
    /// Обновляет сведения о мероприятии.
    /// </summary>
    /// <param name="event">Сведения о мероприятии.</param>
    /// <exception cref="InvalidOperationException">Если мероприятие не найдено.</exception>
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

    /// <summary>
    /// Удаляет мероприятие.
    /// </summary>
    /// <param name="id">Идентификатор мероприятия.</param>
    public bool DeleteEvent(Guid id)
    {
        return EventById.Remove(id);
    }

    #endregion
}
