using ISEA.Application.Features.Contact.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ISEA.Web.Controllers;

public class ContactController : Controller
{
    private readonly IMediator _mediator;

    public ContactController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(string name, string email, string? phone, string? subject, string message)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
        {
            TempData["Error"] = "Please fill in all required fields.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _mediator.Send(new SendContactMessageCommand(name, email, phone, subject, message));

        if (result.Succeeded)
        {
            TempData["Success"] = "Thank you for your message! We will get back to you soon.";
        }
        else
        {
            TempData["Error"] = string.Join(", ", result.Errors);
        }

        return RedirectToAction(nameof(Index));
    }
}
