using ISEA.Application.Common.Interfaces;
using ISEA.Application.DTOs.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ISEA.Application.Features.Events.Queries;

public record GetEventBySlugQuery(string Slug) : IRequest<EventDto?>;

public class GetEventBySlugQueryHandler : IRequestHandler<GetEventBySlugQuery, EventDto?>
{
    private readonly IApplicationDbContext _context;

    public GetEventBySlugQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EventDto?> Handle(GetEventBySlugQuery request, CancellationToken cancellationToken)
    {
        var evt = await _context.Events
            .Include(e => e.Speakers.OrderBy(s => s.DisplayOrder))
            .Include(e => e.Agendas.OrderBy(a => a.StartTime))
            .Include(e => e.Registrations)
            .Where(e => e.Slug == request.Slug && !e.IsDeleted)
            .FirstOrDefaultAsync(cancellationToken);

        if (evt == null) return null;

        evt.ViewCount++;
        await _context.SaveChangesAsync(cancellationToken);

        return new EventDto
        {
            Id = evt.Id,
            Title = evt.Title,
            Slug = evt.Slug,
            Summary = evt.Summary,
            Description = evt.Description,
            FeaturedImageUrl = evt.FeaturedImageUrl,
            EventType = evt.EventType,
            Status = evt.Status,
            StartDate = evt.StartDate,
            EndDate = evt.EndDate,
            Location = evt.Location,
            City = evt.City,
            Country = evt.Country,
            IsOnline = evt.IsOnline,
            OnlineUrl = evt.OnlineUrl,
            RegistrationFee = evt.RegistrationFee,
            MemberDiscount = evt.MemberDiscount,
            MaxAttendees = evt.MaxAttendees,
            RegisteredCount = evt.Registrations.Count,
            RegistrationDeadline = evt.RegistrationDeadline,
            IsFeatured = evt.IsFeatured,
            Speakers = evt.Speakers.Select(s => new EventSpeakerDto
            {
                Id = s.Id,
                Name = s.Name,
                Title = s.Title,
                Organization = s.Organization,
                Bio = s.Bio,
                PhotoUrl = s.PhotoUrl
            }).ToList(),
            Agendas = evt.Agendas.Select(a => new EventAgendaDto
            {
                Id = a.Id,
                Title = a.Title,
                Description = a.Description,
                StartTime = a.StartTime,
                EndTime = a.EndTime,
                Location = a.Location,
                SpeakerName = a.SpeakerName
            }).ToList()
        };
    }
}
