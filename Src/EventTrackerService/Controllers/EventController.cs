using Asp.Versioning;
using EventTrackerService.Api.Data;
using EventTrackerService.Dtos;
using EventTrackerService.Models;
using EventTrackerService.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EventTrackerService.Controllers;

/// <summary>
/// Контроллер мероприятий.
/// </summary>
/// <param name="eventService"></param>
[ApiController]
[ApiVersion("1.0")]
[ApiExplorerSettings(GroupName = "v1")]
[Route("api/v{version:apiVersion}/[controller]")]
public class EventController(IEventService eventService) : ControllerBase
{
    private const string EventNotFoundErrorMessage = "Мероприятие с заданным идентификатором не найдено.";

    private static EventDto CreateEventDto(Event eventModel) => new()
    {
        Id = eventModel.Id,
        Title = eventModel.Title,
        Description = eventModel.Description,
        StartAt = eventModel.StartAt,
        EndAt = eventModel.EndAt
    };

    private static Event CreateEventModel(EventDto eventDto) => new()
    {
        Id = eventDto.Id ?? Guid.Empty,
        Title = eventDto.Title ?? "",
        Description = eventDto.Description,
        StartAt = eventDto.StartAt ?? default,
        EndAt = eventDto.EndAt ?? default
    };

    /// <summary>
    /// Возвращает все мероприятия.
    /// </summary>
    /// <response code="200">Возвращает JSON структурированного ответа с данными и HTTP статус-кодом 200 Ok в случае успеха.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResult<IEnumerable<EventDto>>), StatusCodes.Status200OK)]
    [Produces("application/json")]
    public ActionResult<ApiResult<IEnumerable<EventDto>>> GetAllEvents()
    {
        var eventModels = eventService.GetEvents();

        return new ApiResult<IEnumerable<EventDto>>
        {
            StatusCode = HttpStatusCode.OK,
            Data = eventModels.Select(CreateEventDto)
        };
    }

    /// <summary>
    /// Возвращает одно мероприятие.
    /// </summary>
    /// <param name="id">Идентификатор мероприятия.</param>
    /// <response code="200">Возвращает JSON структурированного ответа с данными и HTTP статус-кодом 200 Ok в случае успеха.</response>
    /// <response code="404">Возвращает JSON структурированного ответа и HTTP статус-кодом 404 NotFound когда мероприятие не найдено.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResult<EventDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
    [Produces("application/json")]
    public IActionResult GetEventById(Guid id)
    {
        var eventModel = eventService.GetEvent(id);

        if (eventModel is null)
        {
            return NotFound(new ApiResult
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = [EventNotFoundErrorMessage]
            });
        }

        return Ok(new ApiResult<EventDto>()
        {
            StatusCode = HttpStatusCode.OK,
            Data = CreateEventDto(eventModel)
        });
    }

    /// <summary>
    /// Создаёт новое мероприятие.
    /// </summary>
    /// <param name="eventDto"></param>
    /// <response code="201">Возвращает JSON структурированного ответа с данными и HTTP статус-кодом 201 Created в случае успеха.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResult<Guid>), StatusCodes.Status201Created)]
    [Produces("application/json")]
    public IActionResult CreateEvent(EventDto eventDto)
    {
        var eventModel = CreateEventModel(eventDto);

        var eventId = eventService.CreateEvent(eventModel);

        return CreatedAtAction(nameof(GetEventById), new { id = eventId },  new ApiResult<Guid>()
        {
            StatusCode = HttpStatusCode.Created,
            Data = eventId
        });
    }

    /// <summary>
    /// Полностью обновляет сведения о мероприятии.
    /// </summary>
    /// <param name="eventDto">Сведения о мероприятии.</param>
    /// <response code="200">Возвращает JSON структурированного ответа с данными и HTTP статус-кодом 200 Ok в случае успеха.</response>
    /// <response code="404">Возвращает JSON структурированного ответа и HTTP статус-кодом 404 NotFound когда мероприятие не найдено.</response>
    [HttpPut]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
    [Produces("application/json")]
    public IActionResult UpdateEvent(EventDto eventDto)
    {
        var eventModel = CreateEventModel(eventDto);

        try
        {
            eventService.UpdateEvent(eventModel);

            return Ok(new ApiResult()
            {
                StatusCode = HttpStatusCode.NoContent
            });
        }
        catch (InvalidOperationException)
        {
            return NotFound(new ApiResult()
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = [EventNotFoundErrorMessage]
            });
        }
    }

    /// <summary>
    /// Отменяет мероприятие.
    /// </summary>
    /// <param name="id">Идентификатор мероприятия.</param>
    /// <returns>Структурированный ответ.</returns>
    /// <response code="200">Возвращает JSON структурированного ответа с данными и HTTP статус-кодом 200 Ok в случае успеха.</response>
    /// <response code="404">Возвращает JSON структурированного ответа и HTTP статус-кодом 404 NotFound когда мероприятие не найдено.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
    [Produces("application/json")]
    public IActionResult RemoveEvent(Guid id)
    {
        bool isDeleted = eventService.DeleteEvent(id);
        if (!isDeleted)
        {
            return NotFound(new ApiResult()
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = [EventNotFoundErrorMessage]
            });
        }

        return Ok(new ApiResult()
        {
            StatusCode = HttpStatusCode.NoContent
        });
    }
}
