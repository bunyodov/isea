using ISEA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ISEA.Infrastructure.Data.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(m => m.LastName).HasMaxLength(100).IsRequired();
        builder.Property(m => m.Email).HasMaxLength(256).IsRequired();
        builder.HasIndex(m => m.Email).IsUnique();
        builder.HasIndex(m => m.UserId);
        builder.Property(m => m.Phone).HasMaxLength(50);
        builder.Property(m => m.Organization).HasMaxLength(200);
        builder.Property(m => m.Position).HasMaxLength(200);
        builder.Property(m => m.Country).HasMaxLength(100);
        builder.Property(m => m.City).HasMaxLength(100);
        builder.Property(m => m.Address).HasMaxLength(500);
        builder.Property(m => m.Bio).HasMaxLength(2000);
        builder.Property(m => m.ProfileImageUrl).HasMaxLength(500);
        builder.Property(m => m.LinkedInUrl).HasMaxLength(500);
        builder.Property(m => m.WebsiteUrl).HasMaxLength(500);
        builder.HasQueryFilter(m => !m.IsDeleted);
    }
}

public class CorporateMemberConfiguration : IEntityTypeConfiguration<CorporateMember>
{
    public void Configure(EntityTypeBuilder<CorporateMember> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.CompanyName).HasMaxLength(300).IsRequired();
        builder.Property(c => c.LogoUrl).HasMaxLength(500);
        builder.Property(c => c.Description).HasMaxLength(2000);
        builder.Property(c => c.WebsiteUrl).HasMaxLength(500);
        builder.Property(c => c.Industry).HasMaxLength(200);
        builder.Property(c => c.Country).HasMaxLength(100);
        builder.Property(c => c.City).HasMaxLength(100);
        builder.Property(c => c.Address).HasMaxLength(500);
        builder.Property(c => c.ContactPersonName).HasMaxLength(200).IsRequired();
        builder.Property(c => c.ContactEmail).HasMaxLength(256).IsRequired();
        builder.Property(c => c.ContactPhone).HasMaxLength(50);
        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}
