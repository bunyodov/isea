using ISEA.Application.Common.Interfaces;
using ISEA.Application.Common.Models;
using ISEA.Application.DTOs.News;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ISEA.Application.Features.News.Queries;

public record GetNewsListQuery : IRequest<PaginatedList<NewsListDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public Guid? CategoryId { get; init; }
    public bool? IsFeatured { get; init; }
    public bool PublishedOnly { get; init; } = true;
}

public class GetNewsListQueryHandler : IRequestHandler<GetNewsListQuery, PaginatedList<NewsListDto>>
{
    private readonly IApplicationDbContext _context;

    public GetNewsListQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<NewsListDto>> Handle(GetNewsListQuery request, CancellationToken cancellationToken)
    {
        var query = _context.News
            .Include(n => n.Category)
            .Where(n => !n.IsDeleted)
            .AsQueryable();

        if (request.PublishedOnly)
            query = query.Where(n => n.IsPublished);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            query = query.Where(n => n.Title.Contains(request.SearchTerm) || n.Summary.Contains(request.SearchTerm));

        if (request.CategoryId.HasValue)
            query = query.Where(n => n.CategoryId == request.CategoryId);

        if (request.IsFeatured.HasValue)
            query = query.Where(n => n.IsFeatured == request.IsFeatured.Value);

        query = query.OrderByDescending(n => n.PublishedAt ?? n.CreatedAt);

        var projectedQuery = query.Select(n => new NewsListDto
        {
            Id = n.Id,
            Title = n.Title,
            Slug = n.Slug,
            Summary = n.Summary,
            FeaturedImageUrl = n.FeaturedImageUrl,
            Author = n.Author,
            PublishedAt = n.PublishedAt,
            IsFeatured = n.IsFeatured,
            CategoryName = n.Category != null ? n.Category.Name : null
        });

        return await PaginatedList<NewsListDto>.CreateAsync(projectedQuery, request.PageNumber, request.PageSize, cancellationToken);
    }
}
