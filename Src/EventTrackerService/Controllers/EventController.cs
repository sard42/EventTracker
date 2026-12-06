using EventTrackerService.Api.Data;
using EventTrackerService.Dtos;
using EventTrackerService.Models;
using EventTrackerService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using System.Net;

namespace EventTrackerService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventController(IEventService eventService)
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
        StartAt = eventDto.StartAt,
        EndAt = eventDto.EndAt
    };

    /// <summary>
    /// Возвращает все мероприятия.
    /// </summary>
    /// <returns>Структурированный ответ.</returns>
    [HttpGet]
    public ApiResult<IEnumerable<EventDto>> GetAllEvents()
    {
        var eventModels = eventService.GetEventList();

        return new ApiResult<IEnumerable<EventDto>>
        {
            StatusCode = HttpStatusCode.OK,
            Data = eventModels.Select(CreateEventDto)
        };
    }

    /// <summary>
    /// Возвращает мероприятие.
    /// </summary>
    /// <param name="id">Идентификатор мероприятия.</param>
    /// <returns>Структурированный ответ.</returns>
    [HttpGet("{id:guid}")]
    public ApiBaseResult GetEventById(Guid id)
    {
        var eventModel = eventService.GetEvent(id);

        if (eventModel is null)
        {
            return new ApiResult
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = [EventNotFoundErrorMessage]
            };
        }

        return new ApiResult<EventDto>()
        {
            StatusCode = HttpStatusCode.OK,
            Data = CreateEventDto(eventModel)
        };
    }

    /// <summary>
    /// Создаёт новое мероприятие.
    /// </summary>
    /// <param name="eventDto"></param>
    /// <returns>Структурированный ответ.</returns>
    [HttpPost]
    public ApiResult<Guid> CreateEvent(EventDto eventDto)
    {
        var eventModel = CreateEventModel(eventDto);

        var eventId = eventService.CreateEvent(eventModel);

        return new()
        {
            StatusCode = HttpStatusCode.Created,
            Data = eventId
        };
    }

    /// <summary>
    /// Полностью обновляет сведения о мероприятии.
    /// </summary>
    /// <param name="eventDto">Сведения о мероприятии.</param>
    /// <returns>Структурированный ответ.</returns>
    [HttpPut]
    public ApiResult UpdateEvent(EventDto eventDto)
    {
        var eventModel = CreateEventModel(eventDto);

        try
        {
            eventService.UpdateEvent(eventModel);

            return new()
            {
                StatusCode = HttpStatusCode.NoContent
            };
        }
        catch (InvalidOperationException)
        {
            return new()
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = [EventNotFoundErrorMessage]
            };
        }
    }

    /// <summary>
    /// Отменяет мероприятие.
    /// </summary>
    /// <param name="id">Идентификатор мероприятия.</param>
    /// <returns>Структурированный ответ.</returns>
    [HttpDelete("{id:guid}")]
    public ApiResult RemoveEvent(Guid id)
    {
        bool isDeleted = eventService.DeleteEvent(id);
        if (!isDeleted)
        {
            return new()
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = [EventNotFoundErrorMessage]
            };
        }

        return new()
        {
            StatusCode = HttpStatusCode.NoContent
        };
    }
}
