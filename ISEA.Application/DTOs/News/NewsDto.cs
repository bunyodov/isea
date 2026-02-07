namespace ISEA.Application.DTOs.News;

public record NewsDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public string? FeaturedImageUrl { get; init; }
    public string? Author { get; init; }
    public bool IsPublished { get; init; }
    public DateTime? PublishedAt { get; init; }
    public bool IsFeatured { get; init; }
    public int ViewCount { get; init; }
    public string? CategoryName { get; init; }
    public List<string> Tags { get; init; } = new();
    public DateTime CreatedAt { get; init; }
}

public record NewsListDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string? FeaturedImageUrl { get; init; }
    public string? Author { get; init; }
    public DateTime? PublishedAt { get; init; }
    public bool IsFeatured { get; init; }
    public string? CategoryName { get; init; }
}

public record CreateNewsDto
{
    public string Title { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public string? FeaturedImageUrl { get; init; }
    public string? Author { get; init; }
    public bool IsPublished { get; init; }
    public bool IsFeatured { get; init; }
    public Guid? CategoryId { get; init; }
    public List<string> Tags { get; init; } = new();
}

public record UpdateNewsDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public string? FeaturedImageUrl { get; init; }
    public string? Author { get; init; }
    public bool IsPublished { get; init; }
    public bool IsFeatured { get; init; }
    public Guid? CategoryId { get; init; }
    public List<string> Tags { get; init; } = new();
}
