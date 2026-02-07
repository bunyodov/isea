using ISEA.Domain.Common;

namespace ISEA.Domain.Entities;

public class Newsletter : BaseEntity
{
    public string Subject { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? PreviewText { get; set; }

    public bool IsSent { get; set; }
    public DateTime? SentAt { get; set; }
    public int SentCount { get; set; }
    public int OpenCount { get; set; }
    public int ClickCount { get; set; }
}
