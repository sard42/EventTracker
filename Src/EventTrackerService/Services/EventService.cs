using EventTrackerService.Models;
using EventTrackerService.Repositories;

namespace EventTrackerService.Services;

/// <summary>
/// Сервис мероприятий.
/// </summary>
public class EventService(IEventRepository eventRepository) : IEventService
{
    #region IEventService

    /// <summary>
    /// Создаёт мероприятие.
    /// </summary>
    /// <param name="event">Сведения о мероприятии.</param>
    /// <returns>Идентификатор мероприятия.</returns>
    public Guid CreateEvent(Event @event)
    {
        var id = Guid.NewGuid();
        @event.Id = id;

        eventRepository.Insert(@event);

        return id;
    }

    /// <summary>
    /// Возвращает список сведений о всех мероприятиях.
    /// </summary>
    /// <returns>Список всех мероприятий.</returns>
    public IReadOnlyCollection<Event> GetEvents() => eventRepository.GetItems();

    /// <summary>
    /// Возвращает сведения о мероприятии.
    /// </summary>
    /// <param name="id">Идентификатор мероприятия.</param>
    /// <returns>Сведения о мероприятии или <code>null</code> когда мероприятие не найдено.</returns>
    public Event? GetEvent(Guid id) => eventRepository.GetItem(id);

    /// <summary>
    /// Обновляет сведения о мероприятии.
    /// </summary>
    /// <param name="event">Сведения о мероприятии.</param>
    /// <exception cref="InvalidOperationException">Если мероприятие не найдено.</exception>
    public void UpdateEvent(Event @event)
    {
        if (!eventRepository.Update(@event))
        {
            throw new InvalidOperationException("Мероприятие не найдено.");
        }
    }

    /// <summary>
    /// Удаляет мероприятие.
    /// </summary>
    /// <param name="id">Идентификатор мероприятия.</param>
    public bool DeleteEvent(Guid id) => eventRepository.Remove(id);

    #endregion
}
