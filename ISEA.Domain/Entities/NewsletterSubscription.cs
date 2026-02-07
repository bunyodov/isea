using ISEA.Domain.Common;

namespace ISEA.Domain.Entities;

public class NewsletterSubscription : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Country { get; set; }

    public Guid? MemberId { get; set; }
    public virtual Member? Member { get; set; }

    public bool IsConfirmed { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public string? ConfirmationToken { get; set; }

    public bool IsUnsubscribed { get; set; }
    public DateTime? UnsubscribedAt { get; set; }
}
