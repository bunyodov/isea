using ISEA.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISEA.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class MembersApiController : ControllerBase
{
    private readonly IApplicationDbContext _context;

    public MembersApiController(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get member statistics
    /// </summary>
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var totalMembers = await _context.Members.CountAsync();
        var activeMembers = await _context.Members.CountAsync(m => m.Status == ISEA.Domain.Enums.MembershipStatus.Active);
        var corporateMembers = await _context.CorporateMembers.CountAsync();

        return Ok(new
        {
            TotalMembers = totalMembers,
            ActiveMembers = activeMembers,
            CorporateMembers = corporateMembers
        });
    }

    /// <summary>
    /// Get all members (Admin only)
    /// </summary>
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetMembers([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var members = await _context.Members
            .OrderByDescending(m => m.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new
            {
                m.Id,
                m.FirstName,
                m.LastName,
                m.Email,
                m.MembershipType,
                m.Status,
                m.CreatedAt
            })
            .ToListAsync();

        var total = await _context.Members.CountAsync();

        return Ok(new
        {
            Items = members,
            TotalCount = total,
            PageNumber = page,
            PageSize = pageSize
        });
    }
}
