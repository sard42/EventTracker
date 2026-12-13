using EventTrackerService.Models;

namespace EventTrackerService.Repositories;

/// <summary>
/// Интерфейс выполнения действий с записями о мероприятиях.
/// </summary>
public interface IEventRepository : IQueryRepository<Event>, ICommandRepository<Event>
{
}