using EventTrackerService.Repositories.Data;

namespace EventTrackerService.Repositories;

/// <summary>
/// Интерфейс получения записей для сущности.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public interface IQueryRepository<out T>
    where T : EntityBase
{
    /// <summary>
    /// Возвращает все записи.
    /// </summary>
    /// <returns>Найденые записи.</returns>
    IReadOnlyCollection<T> GetItems();

    /// <summary>
    /// Возвращает запись по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>Найденая запись.</returns>
    T? GetItem(Guid id);
}
