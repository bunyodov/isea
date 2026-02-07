using ISEA.Domain.Common;

namespace ISEA.Domain.Entities;

public class EventRegistration : BaseEntity
{
    public Guid EventId { get; set; }
    public virtual Event Event { get; set; } = null!;

    public Guid? MemberId { get; set; }
    public virtual Member? Member { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Organization { get; set; }
    public string? Country { get; set; }

    public decimal? AmountPaid { get; set; }
    public string? PaymentReference { get; set; }
    public bool IsPaid { get; set; }

    public bool IsConfirmed { get; set; }
    public bool HasAttended { get; set; }
    public string? SpecialRequirements { get; set; }
}
