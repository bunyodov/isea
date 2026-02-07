using ISEA.Domain.Common;
using ISEA.Domain.Enums;

namespace ISEA.Domain.Entities;

public class Publication : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? Description { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? FileUrl { get; set; }
    public string? ExternalUrl { get; set; }

    public PublicationType Type { get; set; }
    public string? Authors { get; set; }
    public string? Publisher { get; set; }
    public string? ISBN { get; set; }
    public string? DOI { get; set; }
    public string? Volume { get; set; }
    public string? Issue { get; set; }
    public int? Year { get; set; }
    public int? Pages { get; set; }

    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsMemberOnly { get; set; }

    public int DownloadCount { get; set; }
    public int ViewCount { get; set; }
}
