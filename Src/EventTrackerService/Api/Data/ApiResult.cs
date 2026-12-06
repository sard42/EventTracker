using System.Net;

namespace EventTrackerService.Api.Data;

/// <summary>
/// Базовый класс структурированного ответа.
/// </summary>
public class ApiBaseResult
{
    public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

    public required HttpStatusCode StatusCode { get; set; }

    public IList<string>? Errors { get; set; }

    public bool Sucess => Errors?.Count == 0;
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
    public required T Data { get; set; }
}
