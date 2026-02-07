using ISEA.Application.Common.Interfaces;
using ISEA.Application.DTOs.News;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ISEA.Application.Features.News.Queries;

public record GetNewsBySlugQuery(string Slug) : IRequest<NewsDto?>;

public class GetNewsBySlugQueryHandler : IRequestHandler<GetNewsBySlugQuery, NewsDto?>
{
    private readonly IApplicationDbContext _context;

    public GetNewsBySlugQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<NewsDto?> Handle(GetNewsBySlugQuery request, CancellationToken cancellationToken)
    {
        var news = await _context.News
            .Include(n => n.Category)
            .Include(n => n.Tags)
            .Where(n => n.Slug == request.Slug && !n.IsDeleted)
            .FirstOrDefaultAsync(cancellationToken);

        if (news == null) return null;

        news.ViewCount++;
        await _context.SaveChangesAsync(cancellationToken);

        return new NewsDto
        {
            Id = news.Id,
            Title = news.Title,
            Slug = news.Slug,
            Summary = news.Summary,
            Content = news.Content,
            FeaturedImageUrl = news.FeaturedImageUrl,
            Author = news.Author,
            IsPublished = news.IsPublished,
            PublishedAt = news.PublishedAt,
            IsFeatured = news.IsFeatured,
            ViewCount = news.ViewCount,
            CategoryName = news.Category?.Name,
            Tags = news.Tags.Select(t => t.Name).ToList(),
            CreatedAt = news.CreatedAt
        };
    }
}
