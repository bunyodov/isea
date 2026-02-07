using ISEA.Application.Features.Publications.Queries;
using ISEA.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ISEA.Web.Controllers;

public class PublicationsController : Controller
{
    private readonly IMediator _mediator;

    public PublicationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(int page = 1, PublicationType? type = null, int? year = null, string? search = null)
    {
        var query = new GetPublicationsListQuery
        {
            PageNumber = page,
            PageSize = 12,
            Type = type,
            Year = year,
            SearchTerm = search
        };

        var result = await _mediator.Send(query);
        ViewBag.CurrentPage = page;
        ViewBag.PublicationType = type;
        ViewBag.Year = year;
        ViewBag.Search = search;

        return View(result);
    }
}
