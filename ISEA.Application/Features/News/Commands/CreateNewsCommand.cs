using ISEA.Application.Common.Interfaces;
using ISEA.Application.Common.Models;
using ISEA.Application.DTOs.News;
using ISEA.Domain.Entities;
using MediatR;
using System.Text.RegularExpressions;

namespace ISEA.Application.Features.News.Commands;

public record CreateNewsCommand(CreateNewsDto Dto) : IRequest<Result<Guid>>;

public class CreateNewsCommandHandler : IRequestHandler<CreateNewsCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeService _dateTime;
    private readonly ICurrentUserService _currentUser;

    public CreateNewsCommandHandler(
        IApplicationDbContext context,
        IDateTimeService dateTime,
        ICurrentUserService currentUser)
    {
        _context = context;
        _dateTime = dateTime;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(CreateNewsCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var slug = GenerateSlug(dto.Title);

        var news = new Domain.Entities.News
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Slug = slug,
            Summary = dto.Summary,
            Content = dto.Content,
            FeaturedImageUrl = dto.FeaturedImageUrl,
            Author = dto.Author,
            IsPublished = dto.IsPublished,
            PublishedAt = dto.IsPublished ? _dateTime.UtcNow : null,
            IsFeatured = dto.IsFeatured,
            CategoryId = dto.CategoryId,
            CreatedAt = _dateTime.UtcNow,
            CreatedBy = _currentUser.UserId
        };

        _context.News.Add(news);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(news.Id);
    }

    private static string GenerateSlug(string title)
    {
        var slug = title.ToLowerInvariant();
        slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
        slug = Regex.Replace(slug, @"\s+", "-");
        slug = Regex.Replace(slug, @"-+", "-");
        slug = slug.Trim('-');
        return $"{slug}-{DateTime.UtcNow:yyyyMMddHHmmss}";
    }
}
