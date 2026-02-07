using ISEA.Domain.Common;
using ISEA.Domain.Enums;

namespace ISEA.Domain.Entities;

public class Event : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? FeaturedImageUrl { get; set; }

    public EventType EventType { get; set; }
    public EventStatus Status { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? TimeZone { get; set; }

    public string? Location { get; set; }
    public string? VenueAddress { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public bool IsOnline { get; set; }
    public string? OnlineUrl { get; set; }

    public decimal? RegistrationFee { get; set; }
    public decimal? MemberDiscount { get; set; }
    public int? MaxAttendees { get; set; }
    public DateTime? RegistrationDeadline { get; set; }

    public bool IsFeatured { get; set; }
    public int ViewCount { get; set; }

    public virtual ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
    public virtual ICollection<EventSpeaker> Speakers { get; set; } = new List<EventSpeaker>();
    public virtual ICollection<EventAgenda> Agendas { get; set; } = new List<EventAgenda>();
}
