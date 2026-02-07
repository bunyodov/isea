using ISEA.Domain.Enums;

namespace ISEA.Application.DTOs.Publications;

public record PublicationDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Summary { get; init; }
    public string? Description { get; init; }
    public string? CoverImageUrl { get; init; }
    public string? FileUrl { get; init; }
    public string? ExternalUrl { get; init; }
    public PublicationType Type { get; init; }
    public string? Authors { get; init; }
    public string? Publisher { get; init; }
    public string? ISBN { get; init; }
    public string? DOI { get; init; }
    public string? Volume { get; init; }
    public string? Issue { get; init; }
    public int? Year { get; init; }
    public int? Pages { get; init; }
    public bool IsFeatured { get; init; }
    public bool IsMemberOnly { get; init; }
    public int DownloadCount { get; init; }
    public int ViewCount { get; init; }
    public DateTime? PublishedAt { get; init; }
}

public record PublicationListDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Summary { get; init; }
    public string? CoverImageUrl { get; init; }
    public PublicationType Type { get; init; }
    public string? Authors { get; init; }
    public int? Year { get; init; }
    public bool IsFeatured { get; init; }
}

public record CreatePublicationDto
{
    public string Title { get; init; } = string.Empty;
    public string? Summary { get; init; }
    public string? Description { get; init; }
    public string? CoverImageUrl { get; init; }
    public string? FileUrl { get; init; }
    public string? ExternalUrl { get; init; }
    public PublicationType Type { get; init; }
    public string? Authors { get; init; }
    public string? Publisher { get; init; }
    public string? ISBN { get; init; }
    public string? DOI { get; init; }
    public string? Volume { get; init; }
    public string? Issue { get; init; }
    public int? Year { get; init; }
    public int? Pages { get; init; }
    public bool IsPublished { get; init; }
    public bool IsFeatured { get; init; }
    public bool IsMemberOnly { get; init; }
}
