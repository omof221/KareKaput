using KareKaput.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KareKaput.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Service> Services { get; }
    DbSet<Faq> Faqs { get; }
    DbSet<Testimonial> Testimonials { get; }
    DbSet<SliderItem> SliderItems { get; }
    DbSet<GalleryImage> GalleryImages { get; }
    DbSet<DemoRequest> DemoRequests { get; }
    DbSet<DemoRequestReply> DemoRequestReplies { get; }
    DbSet<SiteSetting> SiteSettings { get; }
    DbSet<Page> Pages { get; }
    DbSet<ContactMessage> ContactMessages { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
