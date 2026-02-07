using ISEA.Domain.Common;

namespace ISEA.Domain.Entities;

public class EventSpeaker : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? Organization { get; set; }
    public string? Bio { get; set; }
    public string? PhotoUrl { get; set; }
    public string? Email { get; set; }
    public string? LinkedInUrl { get; set; }

    public int DisplayOrder { get; set; }

    public Guid EventId { get; set; }
    public virtual Event Event { get; set; } = null!;
}
