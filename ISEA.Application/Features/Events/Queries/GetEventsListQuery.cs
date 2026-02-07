using ISEA.Application.Common.Interfaces;
using ISEA.Application.Common.Models;
using ISEA.Application.DTOs.Events;
using ISEA.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ISEA.Application.Features.Events.Queries;

public record GetEventsListQuery : IRequest<PaginatedList<EventListDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public EventType? EventType { get; init; }
    public bool UpcomingOnly { get; init; } = true;
    public bool? IsFeatured { get; init; }
}

public class GetEventsListQueryHandler : IRequestHandler<GetEventsListQuery, PaginatedList<EventListDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeService _dateTime;

    public GetEventsListQueryHandler(IApplicationDbContext context, IDateTimeService dateTime)
    {
        _context = context;
        _dateTime = dateTime;
    }

    public async Task<PaginatedList<EventListDto>> Handle(GetEventsListQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Events
            .Where(e => !e.IsDeleted && e.Status != EventStatus.Draft)
            .AsQueryable();

        if (request.UpcomingOnly)
            query = query.Where(e => e.EndDate >= _dateTime.UtcNow);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            query = query.Where(e => e.Title.Contains(request.SearchTerm) || e.Summary.Contains(request.SearchTerm));

        if (request.EventType.HasValue)
            query = query.Where(e => e.EventType == request.EventType.Value);

        if (request.IsFeatured.HasValue)
            query = query.Where(e => e.IsFeatured == request.IsFeatured.Value);

        query = query.OrderBy(e => e.StartDate);

        var projectedQuery = query.Select(e => new EventListDto
        {
            Id = e.Id,
            Title = e.Title,
            Slug = e.Slug,
            Summary = e.Summary,
            FeaturedImageUrl = e.FeaturedImageUrl,
            EventType = e.EventType,
            Status = e.Status,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            Location = e.Location,
            IsOnline = e.IsOnline,
            IsFeatured = e.IsFeatured
        });

        return await PaginatedList<EventListDto>.CreateAsync(projectedQuery, request.PageNumber, request.PageSize, cancellationToken);
    }
}
