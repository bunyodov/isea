using ISEA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ISEA.Infrastructure.Data.Configurations;

public class PublicationConfiguration : IEntityTypeConfiguration<Publication>
{
    public void Configure(EntityTypeBuilder<Publication> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Title).HasMaxLength(500).IsRequired();
        builder.Property(p => p.Slug).HasMaxLength(500).IsRequired();
        builder.HasIndex(p => p.Slug).IsUnique();
        builder.Property(p => p.Summary).HasMaxLength(1000);
        builder.Property(p => p.CoverImageUrl).HasMaxLength(500);
        builder.Property(p => p.FileUrl).HasMaxLength(500);
        builder.Property(p => p.ExternalUrl).HasMaxLength(500);
        builder.Property(p => p.Authors).HasMaxLength(500);
        builder.Property(p => p.Publisher).HasMaxLength(300);
        builder.Property(p => p.ISBN).HasMaxLength(50);
        builder.Property(p => p.DOI).HasMaxLength(100);
        builder.Property(p => p.Volume).HasMaxLength(50);
        builder.Property(p => p.Issue).HasMaxLength(50);
        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}

public class NewsletterConfiguration : IEntityTypeConfiguration<Newsletter>
{
    public void Configure(EntityTypeBuilder<Newsletter> builder)
    {
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Subject).HasMaxLength(500).IsRequired();
        builder.Property(n => n.Content).IsRequired();
        builder.Property(n => n.PreviewText).HasMaxLength(500);
        builder.HasQueryFilter(n => !n.IsDeleted);
    }
}

public class NewsletterSubscriptionConfiguration : IEntityTypeConfiguration<NewsletterSubscription>
{
    public void Configure(EntityTypeBuilder<NewsletterSubscription> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Email).HasMaxLength(256).IsRequired();
        builder.HasIndex(s => s.Email).IsUnique();
        builder.Property(s => s.FirstName).HasMaxLength(100);
        builder.Property(s => s.LastName).HasMaxLength(100);
        builder.Property(s => s.Country).HasMaxLength(100);
        builder.Property(s => s.ConfirmationToken).HasMaxLength(100);

        builder.HasOne(s => s.Member)
            .WithMany(m => m.NewsletterSubscriptions)
            .HasForeignKey(s => s.MemberId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasQueryFilter(s => !s.IsDeleted);
    }
}

public class PartnerConfiguration : IEntityTypeConfiguration<Partner>
{
    public void Configure(EntityTypeBuilder<Partner> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(300).IsRequired();
        builder.Property(p => p.LogoUrl).HasMaxLength(500);
        builder.Property(p => p.Description).HasMaxLength(1000);
        builder.Property(p => p.WebsiteUrl).HasMaxLength(500);
        builder.Property(p => p.PartnerType).HasMaxLength(100);
        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}

public class PageConfiguration : IEntityTypeConfiguration<Page>
{
    public void Configure(EntityTypeBuilder<Page> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Title).HasMaxLength(300).IsRequired();
        builder.Property(p => p.Slug).HasMaxLength(300).IsRequired();
        builder.HasIndex(p => p.Slug).IsUnique();
        builder.Property(p => p.Content).IsRequired();
        builder.Property(p => p.MetaTitle).HasMaxLength(100);
        builder.Property(p => p.MetaDescription).HasMaxLength(300);
        builder.Property(p => p.FeaturedImageUrl).HasMaxLength(500);

        builder.HasOne(p => p.Parent)
            .WithMany(p => p.Children)
            .HasForeignKey(p => p.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}

public class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(256).IsRequired();
        builder.Property(c => c.Phone).HasMaxLength(50);
        builder.Property(c => c.Subject).HasMaxLength(300);
        builder.Property(c => c.Message).HasMaxLength(5000).IsRequired();
        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}

public class SiteSettingConfiguration : IEntityTypeConfiguration<SiteSetting>
{
    public void Configure(EntityTypeBuilder<SiteSetting> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Key).HasMaxLength(100).IsRequired();
        builder.HasIndex(s => s.Key).IsUnique();
        builder.Property(s => s.Value).HasMaxLength(2000);
        builder.Property(s => s.Description).HasMaxLength(500);
        builder.Property(s => s.Group).HasMaxLength(100);
        builder.Property(s => s.DataType).HasMaxLength(50).IsRequired();
        builder.HasQueryFilter(s => !s.IsDeleted);
    }
}
