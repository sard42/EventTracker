using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

using EventTrackerService.Api.Data;
using EventTrackerService.Dtos;
using EventTrackerService.Models;
using EventTrackerService.Services;


namespace EventTrackerService.Controllers;

/// <summary>
/// Контроллер мероприятий.
/// </summary>
/// <param name="eventService">Сервис мероприятий.</param>
[ApiController]
[ApiVersion("1.0")]
[ApiExplorerSettings(GroupName = "v1")]
[Route("[controller]")]
public class EventsController(IEventService eventService) : ControllerBase
{
    private const string EventNotFoundErrorMessage = "Мероприятие с заданным идентификатором не найдено.";

    private static EventResponseDto CreateEventDto(Event eventModel) => new()
    {
        Id = eventModel.Id,
        Title = eventModel.Title,
        Description = eventModel.Description,
        StartAt = eventModel.StartAt,
        EndAt = eventModel.EndAt
    };

    private static Event CreateEventModel(EventRequestDto eventDto, Guid? id = null) => new()
    {
        Id = id ?? Guid.Empty,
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
    [ProducesResponseType(typeof(ApiResult<IEnumerable<EventRequestDto>>), StatusCodes.Status200OK)]
    [Produces("application/json")]
    public ActionResult<ApiResult<IEnumerable<EventResponseDto>>> GetAllEvents()
    {
        var eventModels = eventService.GetEvents();

        return new ApiResult<IEnumerable<EventResponseDto>>
        {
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
    [ProducesResponseType(typeof(ApiResult<EventResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
    [Produces("application/json")]
    public IActionResult GetEventById(Guid id)
    {
        var eventModel = eventService.GetEvent(id);

        if (eventModel is null)
        {
            return NotFound(new ApiResult
            {
                Errors = [EventNotFoundErrorMessage]
            });
        }

        return Ok(new ApiResult<EventResponseDto>()
        {
            Data = CreateEventDto(eventModel)
        });
    }

    /// <summary>
    /// Создаёт новое мероприятие.
    /// </summary>
    /// <param name="eventDto"></param>
    /// <response code="201">Возвращает JSON структурированного ответа с данными и HTTP статус-кодом 201 Created в случае успеха.</response>
    /// <response code="400">Возвращает структурированного ответ со сведениями об ошибках валидации и HTTP статус-кодом 400 BadRequest.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResult<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status400BadRequest)]
    [Produces("application/json")]
    public IActionResult CreateEvent(EventRequestDto eventDto)
    {
        var eventModel = CreateEventModel(eventDto);

        var eventId = eventService.CreateEvent(eventModel);

        return CreatedAtAction(nameof(GetEventById), new { id = eventId }, new ApiResult<Guid>()
        {
            Data = eventId
        });
    }

    /// <summary>
    /// Полностью обновляет сведения о мероприятии.
    /// </summary>
    /// <param name="id">Идентификатор мероприятия.</param>
    /// <param name="eventDto">Сведения о мероприятии.</param>
    /// <response code="200">Возвращает JSON структурированного ответа с данными и HTTP статус-кодом 200 Ok в случае успеха.</response>
    /// <response code="400">Возвращает структурированного ответ со сведениями об ошибках валидации и HTTP статус-кодом 400 BadRequest.</response>
    /// <response code="404">Возвращает JSON структурированного ответа и HTTP статус-кодом 404 NotFound когда мероприятие не найдено.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
    [Produces("application/json")]
    public IActionResult UpdateEvent(Guid id, EventRequestDto eventDto)
    {
        var eventModel = CreateEventModel(eventDto, id);

        try
        {
            eventService.UpdateEvent(eventModel);

            return NoContent();
        }
        catch (InvalidOperationException)
        {
            return NotFound(new ApiResult()
            {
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
    [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResult), StatusCodes.Status404NotFound)]
    [Produces("application/json")]
    public IActionResult RemoveEvent(Guid id)
    {
        bool isDeleted = eventService.DeleteEvent(id);
        if (!isDeleted)
        {
            return NotFound(new ApiResult()
            {
                Errors = [EventNotFoundErrorMessage]
            });
        }

        return NoContent();
    }
}
