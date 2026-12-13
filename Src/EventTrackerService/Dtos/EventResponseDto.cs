namespace EventTrackerService.Dtos;

/// <summary>
/// Модель ответа для мероприятия.
/// </summary>
public class EventResponseDto
{
    /// <summary>
    /// Возвращает или задает идентификатор.
    /// </summary>
    public Guid Id { get; set; }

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
    public DateTime StartAt { get; set; }

    /// <summary>
    /// Возвращает или задает время окончания.
    /// </summary>
    public DateTime EndAt { get; set; }
}
