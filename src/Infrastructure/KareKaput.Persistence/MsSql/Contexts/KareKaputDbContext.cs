using KareKaput.Application.Interfaces;
using KareKaput.Domain.Entities;
using KareKaput.Persistence.MsSql.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KareKaput.Persistence.MsSql.Contexts;

public class KareKaputDbContext(DbContextOptions<KareKaputDbContext> options)
    : IdentityDbContext<AppUser>(options), IApplicationDbContext
{
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Faq> Faqs => Set<Faq>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();
    public DbSet<SliderItem> SliderItems => Set<SliderItem>();
    public DbSet<GalleryImage> GalleryImages => Set<GalleryImage>();
    public DbSet<DemoRequest> DemoRequests => Set<DemoRequest>();
    public DbSet<DemoRequestReply> DemoRequestReplies => Set<DemoRequestReply>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
    public DbSet<Page> Pages => Set<Page>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(KareKaputDbContext).Assembly);
    }
}
