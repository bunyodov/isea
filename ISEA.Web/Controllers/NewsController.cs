using ISEA.Application.Features.News.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ISEA.Web.Controllers;

public class NewsController : Controller
{
    private readonly IMediator _mediator;

    public NewsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(int page = 1, Guid? categoryId = null, string? search = null)
    {
        var query = new GetNewsListQuery
        {
            PageNumber = page,
            PageSize = 9,
            CategoryId = categoryId,
            SearchTerm = search
        };

        var result = await _mediator.Send(query);
        ViewBag.CurrentPage = page;
        ViewBag.CategoryId = categoryId;
        ViewBag.Search = search;

        return View(result);
    }

    public async Task<IActionResult> Details(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return NotFound();

        var news = await _mediator.Send(new GetNewsBySlugQuery(slug));

        if (news == null)
            return NotFound();

        return View(news);
    }
}
