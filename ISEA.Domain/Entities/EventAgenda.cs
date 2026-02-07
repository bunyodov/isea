using ISEA.Domain.Common;

namespace ISEA.Domain.Entities;

public class EventAgenda : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string? Location { get; set; }
    public string? SpeakerName { get; set; }

    public int DisplayOrder { get; set; }

    public Guid EventId { get; set; }
    public virtual Event Event { get; set; } = null!;
}
