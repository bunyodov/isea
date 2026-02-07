using ISEA.Application.Common.Interfaces;
using ISEA.Application.Common.Models;
using ISEA.Application.DTOs.Publications;
using ISEA.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ISEA.Application.Features.Publications.Queries;

public record GetPublicationsListQuery : IRequest<PaginatedList<PublicationListDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public PublicationType? Type { get; init; }
    public int? Year { get; init; }
    public bool? IsFeatured { get; init; }
}

public class GetPublicationsListQueryHandler : IRequestHandler<GetPublicationsListQuery, PaginatedList<PublicationListDto>>
{
    private readonly IApplicationDbContext _context;

    public GetPublicationsListQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<PublicationListDto>> Handle(GetPublicationsListQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Publications
            .Where(p => !p.IsDeleted && p.IsPublished)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            query = query.Where(p => p.Title.Contains(request.SearchTerm) ||
                                     (p.Authors != null && p.Authors.Contains(request.SearchTerm)));

        if (request.Type.HasValue)
            query = query.Where(p => p.Type == request.Type.Value);

        if (request.Year.HasValue)
            query = query.Where(p => p.Year == request.Year.Value);

        if (request.IsFeatured.HasValue)
            query = query.Where(p => p.IsFeatured == request.IsFeatured.Value);

        query = query.OrderByDescending(p => p.Year).ThenByDescending(p => p.PublishedAt);

        var projectedQuery = query.Select(p => new PublicationListDto
        {
            Id = p.Id,
            Title = p.Title,
            Slug = p.Slug,
            Summary = p.Summary,
            CoverImageUrl = p.CoverImageUrl,
            Type = p.Type,
            Authors = p.Authors,
            Year = p.Year,
            IsFeatured = p.IsFeatured
        });

        return await PaginatedList<PublicationListDto>.CreateAsync(projectedQuery, request.PageNumber, request.PageSize, cancellationToken);
    }
}
