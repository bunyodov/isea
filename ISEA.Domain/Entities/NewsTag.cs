using ISEA.Domain.Common;

namespace ISEA.Domain.Entities;

public class NewsTag : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    public virtual ICollection<News> News { get; set; } = new List<News>();
}
