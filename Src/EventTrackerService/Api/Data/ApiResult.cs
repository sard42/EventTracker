using System.Net;

namespace EventTrackerService.Api.Data;

/// <summary>
/// Базовый класс структурированного ответа.
/// </summary>
public class ApiBaseResult
{
    /// <summary>
    /// Возвращает или задает временную метку ответа.
    /// </summary>
    public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Возвращает или задает HTTP статус-код.
    /// </summary>
    public required HttpStatusCode StatusCode { get; set; }

    /// <summary>
    /// Возвращает или задает сведения об ошибках.
    /// </summary>
    public IList<string>? Errors { get; set; }

    /// <summary>
    /// Возвращает признак успешности выполнения запроса.
    /// </summary>
    public bool Sucess => (Errors?.Count ?? 0) == 0;
}

/// <summary>
/// Структурированный ответ без возвращаемых данных.
/// </summary>
public class ApiResult : ApiBaseResult
{
}

/// <summary>
/// Структурированный ответ с возвращаемыми данныйми.
/// </summary>
/// <typeparam name="T">Возвращаемые данные.</typeparam>
public class ApiResult<T> : ApiBaseResult
{
    /// <summary>
    /// Возвращает данные ответа.
    /// </summary>
    public required T Data { get; set; }
}
