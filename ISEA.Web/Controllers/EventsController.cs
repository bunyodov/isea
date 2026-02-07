using ISEA.Application.DTOs.Events;
using ISEA.Application.Features.Events.Commands;
using ISEA.Application.Features.Events.Queries;
using ISEA.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ISEA.Web.Controllers;

public class EventsController : Controller
{
    private readonly IMediator _mediator;

    public EventsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(int page = 1, EventType? type = null, bool upcoming = true)
    {
        var query = new GetEventsListQuery
        {
            PageNumber = page,
            PageSize = 9,
            EventType = type,
            UpcomingOnly = upcoming
        };

        var result = await _mediator.Send(query);
        ViewBag.CurrentPage = page;
        ViewBag.EventType = type;
        ViewBag.Upcoming = upcoming;

        return View(result);
    }

    public async Task<IActionResult> Details(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return NotFound();

        var evt = await _mediator.Send(new GetEventBySlugQuery(slug));

        if (evt == null)
            return NotFound();

        return View(evt);
    }

    [HttpGet]
    public async Task<IActionResult> Register(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return NotFound();

        var evt = await _mediator.Send(new GetEventBySlugQuery(slug));

        if (evt == null)
            return NotFound();

        ViewBag.Event = evt;
        return View(new EventRegistrationDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(Guid eventId, EventRegistrationDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var result = await _mediator.Send(new RegisterForEventCommand(eventId, dto));

        if (result.Succeeded)
        {
            TempData["Success"] = "You have successfully registered for this event!";
            return RedirectToAction(nameof(Index));
        }

        TempData["Error"] = string.Join(", ", result.Errors);
        return View(dto);
    }
}
