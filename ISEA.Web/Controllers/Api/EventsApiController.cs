using ISEA.Application.Features.Events.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ISEA.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class EventsApiController : ControllerBase
{
    private readonly IMediator _mediator;

    public EventsApiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all events with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetEvents([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _mediator.Send(new GetEventsListQuery
        {
            PageNumber = page,
            PageSize = pageSize
        });
        return Ok(result);
    }

    /// <summary>
    /// Get upcoming events
    /// </summary>
    [HttpGet("upcoming")]
    public async Task<IActionResult> GetUpcomingEvents()
    {
        var result = await _mediator.Send(new GetEventsListQuery
        {
            UpcomingOnly = true,
            PageSize = 5
        });
        return Ok(result);
    }
}
