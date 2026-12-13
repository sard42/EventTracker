namespace EventTrackerService.Repositories.Data;

/// <summary>
/// Базовый класс сущности.
/// </summary>
public class EntityBase
{
    /// <summary>
    /// Возвращает или задает идентификатор.
    /// </summary>
    public Guid Id { get; set; }
}
