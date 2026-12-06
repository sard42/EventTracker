using EventTrackerService.Models;

namespace EventTrackerService.Services;

/// <summary>
/// Интерфейс сервиса мероприятий.
/// </summary>
public interface IEventService
{
    /// <summary>
    /// Создаёт мероприятие.
    /// </summary>
    /// <param name="event">Сведения о мероприятии.</param>
    /// <returns>Идентификатор мероприятия.</returns>
    public Guid CreateEvent(Event @event);

    /// <summary>
    /// Возвращает список сведений о всех мероприятиях.
    /// </summary>
    /// <returns>Список всех мероприятий.</returns>
    public IReadOnlyCollection<Event> GetEventList();

    /// <summary>
    /// Возвращает сведения о мероприятии.
    /// </summary>
    /// <param name="id">Идентификатор мероприятия.</param>
    /// <returns>Сведения о мероприятии или <code>null</code> когда мероприятие не найдено.</returns>
    public Event? GetEvent(Guid id);

    /// <summary>
    /// Обновляет сведения о мероприятии.
    /// </summary>
    /// <param name="event">Сведения о мероприятии.</param>
    /// <exception cref="InvalidOperationException">Если мероприятие не найдено.</exception>
    public void UpdateEvent(Event @event);

    /// <summary>
    /// Удаляет мероприятие.
    /// </summary>
    /// <param name="id">Идентификатор мероприятия.</param>
    public bool DeleteEvent(Guid id);
}
