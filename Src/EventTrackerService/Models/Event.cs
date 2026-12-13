using EventTrackerService.Repositories.Data;

namespace EventTrackerService.Models;

/// <summary>
/// Мероприятие.
/// </summary>
public class Event : EntityBase
{
    /// <summary>
    /// Возвращает или задает заголовок.
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    /// Возвращает или задает описание.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Возвращает или задает время начала.
    /// </summary>
    public required DateTime StartAt { get; set; }

    /// <summary>
    /// Возвращает или задает время окончания.
    /// </summary>
    public required DateTime EndAt { get; set; }
}
