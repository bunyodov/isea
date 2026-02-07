using System.Diagnostics;
using ISEA.Application.Features.News.Queries;
using ISEA.Application.Features.Events.Queries;
using ISEA.Application.Features.Newsletter.Commands;
using ISEA.Web.Models;
using ISEA.Web.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ISEA.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IMediator _mediator;

    public HomeController(ILogger<HomeController> logger, IMediator mediator)
    {
        _logger = logger;
        _mediator = mediator;
    }

    public async Task<IActionResult> Index()
    {
        var news = await _mediator.Send(new GetNewsListQuery { PageSize = 4, IsFeatured = true });
        var events = await _mediator.Send(new GetEventsListQuery { PageSize = 3, UpcomingOnly = true });

        var viewModel = new HomeViewModel
        {
            FeaturedNews = news.Items,
            UpcomingEvents = events.Items
        };

        return View(viewModel);
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Mission()
    {
        return View();
    }

    public IActionResult Board()
    {
        return View();
    }

    public IActionResult Partners()
    {
        return View();
    }

    public IActionResult Research()
    {
        return View();
    }

    public IActionResult Webinars()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubscribeNewsletter(string email, string? firstName, string? lastName, string? country)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            TempData["Error"] = "Email is required.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _mediator.Send(new SubscribeNewsletterCommand(email, firstName, lastName, country));

        if (result.Succeeded)
        {
            TempData["Success"] = "Thank you for subscribing to our newsletter!";
        }
        else
        {
            TempData["Error"] = string.Join(", ", result.Errors);
        }

        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
