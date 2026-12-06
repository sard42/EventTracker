using System.ComponentModel.DataAnnotations;

namespace EventTrackerService.Dtos;

/// <summary>
/// Модель запроса для мероприятия.
/// </summary>
public class EventDto : IValidatableObject
{
    /// <summary>
    /// Возвращает или задает идентификатор.
    /// </summary>
    public Guid? Id { get; set; }

    /// <summary>
    /// Возвращает или задает заголовок.
    /// </summary>
    [Required(ErrorMessage = "Заголовок обязателен для заполнения.")]
    public string? Title { get; set; }

    /// <summary>
    /// Возвращает или задает описание.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Возвращает или задает время начала.
    /// </summary>
    [Required(ErrorMessage = "Время начала обязательно для заполнения.")]
    public DateTime? StartAt { get; set; }

    /// <summary>
    /// Возвращает или задает время окончания.
    /// </summary>
    [Required(ErrorMessage = "Время окончания обязательно для заполнения.")]
    public DateTime? EndAt { get; set; }


    #region IValidatableObject

    /// <summary>
    /// Выполняет самовалидацию модели.
    /// </summary>
    /// <param name="validationContext">Контекст валидации.</param>
    /// <returns>Перечисление ошибок валидации.</returns>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndAt <= StartAt)
            yield return new ValidationResult
            (
                "Время окончания должно быть позже времени начала.",
                [nameof(EndAt)]
            );
    }

    #endregion
}
