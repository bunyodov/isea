using ISEA.Application.Features.News.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ISEA.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class NewsApiController : ControllerBase
{
    private readonly IMediator _mediator;

    public NewsApiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all news with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetNews([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _mediator.Send(new GetNewsListQuery
        {
            PageNumber = page,
            PageSize = pageSize
        });
        return Ok(result);
    }

    /// <summary>
    /// Get featured news
    /// </summary>
    [HttpGet("featured")]
    public async Task<IActionResult> GetFeaturedNews()
    {
        var result = await _mediator.Send(new GetNewsListQuery
        {
            IsFeatured = true,
            PageSize = 5
        });
        return Ok(result);
    }
}
