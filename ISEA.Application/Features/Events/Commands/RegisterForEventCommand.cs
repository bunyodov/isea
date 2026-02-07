using ISEA.Application.Common.Interfaces;
using ISEA.Application.Common.Models;
using ISEA.Application.DTOs.Events;
using ISEA.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ISEA.Application.Features.Events.Commands;

public record RegisterForEventCommand(Guid EventId, EventRegistrationDto Dto) : IRequest<Result<Guid>>;

public class RegisterForEventCommandHandler : IRequestHandler<RegisterForEventCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeService _dateTime;
    private readonly IEmailService _emailService;

    public RegisterForEventCommandHandler(
        IApplicationDbContext context,
        IDateTimeService dateTime,
        IEmailService emailService)
    {
        _context = context;
        _dateTime = dateTime;
        _emailService = emailService;
    }

    public async Task<Result<Guid>> Handle(RegisterForEventCommand request, CancellationToken cancellationToken)
    {
        var evt = await _context.Events
            .Include(e => e.Registrations)
            .FirstOrDefaultAsync(e => e.Id == request.EventId && !e.IsDeleted, cancellationToken);

        if (evt == null)
            return Result<Guid>.Failure("Event not found.");

        if (evt.RegistrationDeadline.HasValue && evt.RegistrationDeadline < _dateTime.UtcNow)
            return Result<Guid>.Failure("Registration deadline has passed.");

        if (evt.MaxAttendees.HasValue && evt.Registrations.Count >= evt.MaxAttendees)
            return Result<Guid>.Failure("Event is full.");

        var existingRegistration = await _context.EventRegistrations
            .FirstOrDefaultAsync(r => r.EventId == request.EventId && r.Email == request.Dto.Email, cancellationToken);

        if (existingRegistration != null)
            return Result<Guid>.Failure("You are already registered for this event.");

        var registration = new EventRegistration
        {
            Id = Guid.NewGuid(),
            EventId = request.EventId,
            FirstName = request.Dto.FirstName,
            LastName = request.Dto.LastName,
            Email = request.Dto.Email,
            Phone = request.Dto.Phone,
            Organization = request.Dto.Organization,
            Country = request.Dto.Country,
            SpecialRequirements = request.Dto.SpecialRequirements,
            CreatedAt = _dateTime.UtcNow
        };

        _context.EventRegistrations.Add(registration);
        await _context.SaveChangesAsync(cancellationToken);

        await _emailService.SendTemplateEmailAsync(
            request.Dto.Email,
            "EventRegistrationConfirmation",
            new { Event = evt, Registration = registration },
            cancellationToken);

        return Result<Guid>.Success(registration.Id);
    }
}
