using ISEA.Domain.Enums;

namespace ISEA.Application.DTOs.Members;

public record MemberDto
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string? Organization { get; init; }
    public string? Position { get; init; }
    public string? Country { get; init; }
    public string? City { get; init; }
    public string? Bio { get; init; }
    public string? ProfileImageUrl { get; init; }
    public string? LinkedInUrl { get; init; }
    public string? WebsiteUrl { get; init; }
    public MembershipType MembershipType { get; init; }
    public MembershipStatus Status { get; init; }
    public DateTime? MembershipStartDate { get; init; }
    public DateTime? MembershipEndDate { get; init; }
}

public record MemberListDto
{
    public Guid Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Organization { get; init; }
    public string? Country { get; init; }
    public MembershipType MembershipType { get; init; }
    public MembershipStatus Status { get; init; }
}

public record CorporateMemberDto
{
    public Guid Id { get; init; }
    public string CompanyName { get; init; } = string.Empty;
    public string? LogoUrl { get; init; }
    public string? Description { get; init; }
    public string? WebsiteUrl { get; init; }
    public string? Industry { get; init; }
    public string? Country { get; init; }
    public MembershipStatus Status { get; init; }
    public bool IsFeatured { get; init; }
}

public record CreateMemberDto
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string? Organization { get; init; }
    public string? Position { get; init; }
    public string? Country { get; init; }
    public string? City { get; init; }
    public MembershipType MembershipType { get; init; }
}

public record UpdateMemberDto
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string? Organization { get; init; }
    public string? Position { get; init; }
    public string? Country { get; init; }
    public string? City { get; init; }
    public string? Address { get; init; }
    public string? Bio { get; init; }
    public string? LinkedInUrl { get; init; }
    public string? WebsiteUrl { get; init; }
}
