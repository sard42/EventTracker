using EventTrackerService.Models;

namespace EventTrackerService.Repositories;

/// <summary>
/// Репозиторий мероприятий.
/// </summary>
public class InMemoryEventRepository : InMemoryRepositoryBase<Event>, IEventRepository
{
    /// <summary>
    /// Выполняет обновление найденной записи.
    /// </summary>
    /// <param name="target">Найденная запись.</param>
    /// <param name="item">Новая запись.</param>
    protected override void UpdateItem(Event target, Event item)
    {
        target.Title = item.Title;
        target.Description = item.Description;
        target.StartAt = item.StartAt;
        target.EndAt = item.EndAt;
    }
}
