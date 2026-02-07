using ISEA.Domain.Common;
using ISEA.Domain.Enums;

namespace ISEA.Domain.Entities;

public class CorporateMember : BaseEntity
{
    public string CompanyName { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? Description { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? Industry { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? Address { get; set; }

    public string ContactPersonName { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string? ContactPhone { get; set; }

    public MembershipStatus Status { get; set; }
    public DateTime? MembershipStartDate { get; set; }
    public DateTime? MembershipEndDate { get; set; }

    public bool IsFeatured { get; set; }
    public int DisplayOrder { get; set; }
}
