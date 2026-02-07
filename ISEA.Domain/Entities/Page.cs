using ISEA.Domain.Common;

namespace ISEA.Domain.Entities;

public class Page : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? FeaturedImageUrl { get; set; }

    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public int DisplayOrder { get; set; }

    public Guid? ParentId { get; set; }
    public virtual Page? Parent { get; set; }
    public virtual ICollection<Page> Children { get; set; } = new List<Page>();
}
