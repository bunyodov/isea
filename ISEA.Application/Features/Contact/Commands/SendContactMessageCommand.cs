using ISEA.Application.Common.Interfaces;
using ISEA.Application.Common.Models;
using ISEA.Domain.Entities;
using MediatR;

namespace ISEA.Application.Features.Contact.Commands;

public record SendContactMessageCommand(
    string Name,
    string Email,
    string? Phone,
    string? Subject,
    string Message) : IRequest<Result>;

public class SendContactMessageCommandHandler : IRequestHandler<SendContactMessageCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeService _dateTime;
    private readonly IEmailService _emailService;

    public SendContactMessageCommandHandler(
        IApplicationDbContext context,
        IDateTimeService dateTime,
        IEmailService emailService)
    {
        _context = context;
        _dateTime = dateTime;
        _emailService = emailService;
    }

    public async Task<Result> Handle(SendContactMessageCommand request, CancellationToken cancellationToken)
    {
        var message = new ContactMessage
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            Phone = request.Phone,
            Subject = request.Subject,
            Message = request.Message,
            CreatedAt = _dateTime.UtcNow
        };

        _context.ContactMessages.Add(message);
        await _context.SaveChangesAsync(cancellationToken);

        await _emailService.SendEmailAsync(
            "admin@isea.org",
            $"New Contact Message: {request.Subject ?? "No Subject"}",
            $"<p><strong>From:</strong> {request.Name} ({request.Email})</p>" +
            $"<p><strong>Phone:</strong> {request.Phone ?? "N/A"}</p>" +
            $"<p><strong>Message:</strong></p><p>{request.Message}</p>",
            true,
            cancellationToken);

        return Result.Success();
    }
}
