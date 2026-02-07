using ISEA.Domain.Common;

namespace ISEA.Domain.Entities;

public class News : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? FeaturedImageUrl { get; set; }
    public string? Author { get; set; }

    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public bool IsFeatured { get; set; }

    public int ViewCount { get; set; }

    public Guid? CategoryId { get; set; }
    public virtual NewsCategory? Category { get; set; }

    public virtual ICollection<NewsTag> Tags { get; set; } = new List<NewsTag>();
}
