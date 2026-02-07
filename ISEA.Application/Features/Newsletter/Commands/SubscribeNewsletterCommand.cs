using ISEA.Application.Common.Interfaces;
using ISEA.Application.Common.Models;
using ISEA.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ISEA.Application.Features.Newsletter.Commands;

public record SubscribeNewsletterCommand(string Email, string? FirstName, string? LastName, string? Country) : IRequest<Result>;

public class SubscribeNewsletterCommandHandler : IRequestHandler<SubscribeNewsletterCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeService _dateTime;
    private readonly IEmailService _emailService;

    public SubscribeNewsletterCommandHandler(
        IApplicationDbContext context,
        IDateTimeService dateTime,
        IEmailService emailService)
    {
        _context = context;
        _dateTime = dateTime;
        _emailService = emailService;
    }

    public async Task<Result> Handle(SubscribeNewsletterCommand request, CancellationToken cancellationToken)
    {
        var existing = await _context.NewsletterSubscriptions
            .FirstOrDefaultAsync(s => s.Email == request.Email, cancellationToken);

        if (existing != null)
        {
            if (existing.IsConfirmed && !existing.IsUnsubscribed)
                return Result.Failure("This email is already subscribed.");

            if (existing.IsUnsubscribed)
            {
                existing.IsUnsubscribed = false;
                existing.UnsubscribedAt = null;
                existing.ConfirmationToken = Guid.NewGuid().ToString();
                existing.UpdatedAt = _dateTime.UtcNow;
            }
        }
        else
        {
            var subscription = new NewsletterSubscription
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Country = request.Country,
                ConfirmationToken = Guid.NewGuid().ToString(),
                CreatedAt = _dateTime.UtcNow
            };

            _context.NewsletterSubscriptions.Add(subscription);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
