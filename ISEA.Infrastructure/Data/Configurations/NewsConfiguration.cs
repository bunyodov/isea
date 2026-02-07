using ISEA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ISEA.Infrastructure.Data.Configurations;

public class NewsConfiguration : IEntityTypeConfiguration<News>
{
    public void Configure(EntityTypeBuilder<News> builder)
    {
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Title).HasMaxLength(500).IsRequired();
        builder.Property(n => n.Slug).HasMaxLength(500).IsRequired();
        builder.HasIndex(n => n.Slug).IsUnique();
        builder.Property(n => n.Summary).HasMaxLength(1000).IsRequired();
        builder.Property(n => n.Content).IsRequired();
        builder.Property(n => n.FeaturedImageUrl).HasMaxLength(500);
        builder.Property(n => n.Author).HasMaxLength(200);

        builder.HasOne(n => n.Category)
            .WithMany(c => c.News)
            .HasForeignKey(n => n.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(n => n.Tags)
            .WithMany(t => t.News)
            .UsingEntity(j => j.ToTable("NewsNewsTags"));

        builder.HasQueryFilter(n => !n.IsDeleted);
    }
}

public class NewsCategoryConfiguration : IEntityTypeConfiguration<NewsCategory>
{
    public void Configure(EntityTypeBuilder<NewsCategory> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Slug).HasMaxLength(200).IsRequired();
        builder.HasIndex(c => c.Slug).IsUnique();
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}

public class NewsTagConfiguration : IEntityTypeConfiguration<NewsTag>
{
    public void Configure(EntityTypeBuilder<NewsTag> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Name).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Slug).HasMaxLength(100).IsRequired();
        builder.HasIndex(t => t.Slug).IsUnique();
        builder.HasQueryFilter(t => !t.IsDeleted);
    }
}
