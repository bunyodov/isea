using ISEA.Domain.Common;

namespace ISEA.Domain.Entities;

public class ContactMessage : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Subject { get; set; }
    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public bool IsReplied { get; set; }
    public DateTime? RepliedAt { get; set; }
    public string? ReplyContent { get; set; }
}
