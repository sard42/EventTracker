using EventTrackerService.Repositories.Data;

namespace EventTrackerService.Repositories;

/// <summary>
/// Интерфейс выполнения действий с записями о сущностях.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public interface ICommandRepository<in T>
    where T : EntityBase
{
    /// <summary>
    /// Добавляет запись.
    /// </summary>
    /// <param name="item">Запись.</param>
    void Insert(T item);

    /// <summary>
    /// Обновляет запись.
    /// </summary>
    /// <param name="item">Запись.</param>
    /// <returns>Когда запись найдена <c>true</c>, иначе - <c>false</c>.</returns>
    bool Update(T item);

    /// <summary>
    /// Удаляет запись.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>В случае успешного удаления <c>true</c>, иначе - <c>false</c>.</returns>
    bool Remove(Guid id);
}