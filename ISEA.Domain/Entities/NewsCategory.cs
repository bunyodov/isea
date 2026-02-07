using ISEA.Domain.Common;

namespace ISEA.Domain.Entities;

public class NewsCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }

    public virtual ICollection<News> News { get; set; } = new List<News>();
}
