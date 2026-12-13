using System.Collections.Concurrent;

using EventTrackerService.Repositories.Data;


namespace EventTrackerService.Repositories;

/// <summary>
/// Базовый класс репозитория в памяти.
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class InMemoryRepositoryBase<T> : IQueryRepository<T>, ICommandRepository<T>
    where T : EntityBase
{
    private readonly ConcurrentDictionary<Guid, T> _eventById = [];

    /// <summary>
    /// Выполняет обновление найденной записи.
    /// </summary>
    /// <param name="target">Найденная запись.</param>
    /// <param name="item">Новая запись.</param>
    protected abstract void UpdateItem(T target, T item);


    #region IQueryRepository<T>

    /// <summary>
    /// Возвращает все записи.
    /// </summary>
    /// <returns>Найденые записи.</returns>
    public IReadOnlyCollection<T> GetItems()
    {
        return [.. _eventById.Values];
    }

    /// <summary>
    /// Возвращает запись по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>Найденая запись.</returns>
    public T? GetItem(Guid id)
    {
        return _eventById.TryGetValue(id, out var item) ? item : null;
    }

    #endregion

    #region ICommandRepository<T>

    /// <summary>
    /// Добавляет запись.
    /// </summary>
    /// <param name="item">Запись.</param>
    /// <returns>Идентификатор добавленной записи.</returns>
    public void Insert(T item)
    {
        if (item.Id == Guid.Empty)
        {
            throw new ArgumentException("Не задан идентификатор записи.");
        }

        _eventById[item.Id] = item;
    }

    /// <summary>
    /// Обновляет запись.
    /// </summary>
    /// <param name="item">Запись.</param>
    /// <returns>Когда запись найдена <c>true</c>, иначе - <c>false</c>.</returns>
    public bool Update(T item)
    {
        if (!_eventById.TryGetValue(item.Id, out var target))
        {
            return false;
        }

        UpdateItem(target, item);
        return true;
    }

    /// <summary>
    /// Удаляет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>В случае успешного удаления <c>true</c>, иначе - <c>false</c>.</returns>
    public bool Remove(Guid id)
    {
        return _eventById.Remove(id, out _);
    }

    #endregion
}
