using ISEA.Domain.Common;

namespace ISEA.Domain.Entities;

public class Partner : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? Description { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? PartnerType { get; set; }

    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
}
