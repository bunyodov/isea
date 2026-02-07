using ISEA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ISEA.Infrastructure.Data.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(500).IsRequired();
        builder.Property(e => e.Slug).HasMaxLength(500).IsRequired();
        builder.HasIndex(e => e.Slug).IsUnique();
        builder.Property(e => e.Summary).HasMaxLength(1000).IsRequired();
        builder.Property(e => e.Description).IsRequired();
        builder.Property(e => e.FeaturedImageUrl).HasMaxLength(500);
        builder.Property(e => e.Location).HasMaxLength(500);
        builder.Property(e => e.VenueAddress).HasMaxLength(500);
        builder.Property(e => e.City).HasMaxLength(100);
        builder.Property(e => e.Country).HasMaxLength(100);
        builder.Property(e => e.TimeZone).HasMaxLength(100);
        builder.Property(e => e.OnlineUrl).HasMaxLength(500);
        builder.Property(e => e.RegistrationFee).HasPrecision(18, 2);
        builder.Property(e => e.MemberDiscount).HasPrecision(18, 2);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class EventRegistrationConfiguration : IEntityTypeConfiguration<EventRegistration>
{
    public void Configure(EntityTypeBuilder<EventRegistration> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(r => r.LastName).HasMaxLength(100).IsRequired();
        builder.Property(r => r.Email).HasMaxLength(256).IsRequired();
        builder.Property(r => r.Phone).HasMaxLength(50);
        builder.Property(r => r.Organization).HasMaxLength(200);
        builder.Property(r => r.Country).HasMaxLength(100);
        builder.Property(r => r.PaymentReference).HasMaxLength(200);
        builder.Property(r => r.SpecialRequirements).HasMaxLength(1000);
        builder.Property(r => r.AmountPaid).HasPrecision(18, 2);

        builder.HasOne(r => r.Event)
            .WithMany(e => e.Registrations)
            .HasForeignKey(r => r.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.Member)
            .WithMany(m => m.EventRegistrations)
            .HasForeignKey(r => r.MemberId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasQueryFilter(r => !r.IsDeleted);
    }
}

public class EventSpeakerConfiguration : IEntityTypeConfiguration<EventSpeaker>
{
    public void Configure(EntityTypeBuilder<EventSpeaker> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Name).HasMaxLength(200).IsRequired();
        builder.Property(s => s.Title).HasMaxLength(200);
        builder.Property(s => s.Organization).HasMaxLength(300);
        builder.Property(s => s.Bio).HasMaxLength(2000);
        builder.Property(s => s.PhotoUrl).HasMaxLength(500);
        builder.Property(s => s.Email).HasMaxLength(256);
        builder.Property(s => s.LinkedInUrl).HasMaxLength(500);

        builder.HasOne(s => s.Event)
            .WithMany(e => e.Speakers)
            .HasForeignKey(s => s.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(s => !s.IsDeleted);
    }
}

public class EventAgendaConfiguration : IEntityTypeConfiguration<EventAgenda>
{
    public void Configure(EntityTypeBuilder<EventAgenda> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Title).HasMaxLength(300).IsRequired();
        builder.Property(a => a.Description).HasMaxLength(1000);
        builder.Property(a => a.Location).HasMaxLength(200);
        builder.Property(a => a.SpeakerName).HasMaxLength(200);

        builder.HasOne(a => a.Event)
            .WithMany(e => e.Agendas)
            .HasForeignKey(a => a.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(a => !a.IsDeleted);
    }
}
