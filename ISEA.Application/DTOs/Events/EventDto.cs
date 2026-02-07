using ISEA.Domain.Enums;

namespace ISEA.Application.DTOs.Events;

public record EventDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string? FeaturedImageUrl { get; init; }
    public EventType EventType { get; init; }
    public EventStatus Status { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public string? Location { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public bool IsOnline { get; init; }
    public string? OnlineUrl { get; init; }
    public decimal? RegistrationFee { get; init; }
    public decimal? MemberDiscount { get; init; }
    public int? MaxAttendees { get; init; }
    public int RegisteredCount { get; init; }
    public DateTime? RegistrationDeadline { get; init; }
    public bool IsFeatured { get; init; }
    public List<EventSpeakerDto> Speakers { get; init; } = new();
    public List<EventAgendaDto> Agendas { get; init; } = new();
}

public record EventListDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string? FeaturedImageUrl { get; init; }
    public EventType EventType { get; init; }
    public EventStatus Status { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public string? Location { get; init; }
    public bool IsOnline { get; init; }
    public bool IsFeatured { get; init; }
}

public record EventSpeakerDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Title { get; init; }
    public string? Organization { get; init; }
    public string? Bio { get; init; }
    public string? PhotoUrl { get; init; }
}

public record EventAgendaDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; init; }
    public string? Location { get; init; }
    public string? SpeakerName { get; init; }
}

public record CreateEventDto
{
    public string Title { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string? FeaturedImageUrl { get; init; }
    public EventType EventType { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public string? Location { get; init; }
    public string? VenueAddress { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public bool IsOnline { get; init; }
    public string? OnlineUrl { get; init; }
    public decimal? RegistrationFee { get; init; }
    public decimal? MemberDiscount { get; init; }
    public int? MaxAttendees { get; init; }
    public DateTime? RegistrationDeadline { get; init; }
}

public record EventRegistrationDto
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string? Organization { get; init; }
    public string? Country { get; init; }
    public string? SpecialRequirements { get; init; }
}
