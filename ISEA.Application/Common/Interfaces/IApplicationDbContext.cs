using ISEA.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ISEA.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Member> Members { get; }
    DbSet<CorporateMember> CorporateMembers { get; }
    DbSet<News> News { get; }
    DbSet<NewsCategory> NewsCategories { get; }
    DbSet<NewsTag> NewsTags { get; }
    DbSet<Event> Events { get; }
    DbSet<EventRegistration> EventRegistrations { get; }
    DbSet<EventSpeaker> EventSpeakers { get; }
    DbSet<EventAgenda> EventAgendas { get; }
    DbSet<Publication> Publications { get; }
    DbSet<Newsletter> Newsletters { get; }
    DbSet<NewsletterSubscription> NewsletterSubscriptions { get; }
    DbSet<Partner> Partners { get; }
    DbSet<Page> Pages { get; }
    DbSet<ContactMessage> ContactMessages { get; }
    DbSet<SiteSetting> SiteSettings { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
