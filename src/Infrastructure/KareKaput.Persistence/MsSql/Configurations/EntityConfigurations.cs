using KareKaput.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KareKaput.Persistence.MsSql.Configurations;

public sealed class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> b)
    {
        b.Property(x => x.Title).HasMaxLength(150).IsRequired();
        b.Property(x => x.ShortDescription).HasMaxLength(500).IsRequired();
        b.Property(x => x.ColorHex).HasMaxLength(7).IsRequired();
        b.Property(x => x.Icon).HasMaxLength(100);
        b.Property(x => x.ImagePath).HasMaxLength(500);
        b.HasIndex(x => new { x.IsActive, x.IsDeleted, x.DisplayOrder });
    }
}

public sealed class FaqConfiguration : IEntityTypeConfiguration<Faq>
{
    public void Configure(EntityTypeBuilder<Faq> b)
    {
        b.Property(x => x.Question).HasMaxLength(300).IsRequired();
        b.Property(x => x.Answer).IsRequired();
        b.HasIndex(x => new { x.IsActive, x.IsDeleted, x.DisplayOrder });
    }
}

public sealed class TestimonialConfiguration : IEntityTypeConfiguration<Testimonial>
{
    public void Configure(EntityTypeBuilder<Testimonial> b)
    {
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.Property(x => x.CompanyName).HasMaxLength(150);
        b.Property(x => x.Content).HasMaxLength(1000).IsRequired();
    }
}

public sealed class SliderItemConfiguration : IEntityTypeConfiguration<SliderItem>
{
    public void Configure(EntityTypeBuilder<SliderItem> b)
    {
        b.Property(x => x.Title).HasMaxLength(200).IsRequired();
        b.Property(x => x.Subtitle).HasMaxLength(300);
        b.Property(x => x.ImagePath).HasMaxLength(500).IsRequired();
        b.Property(x => x.ButtonText).HasMaxLength(50);
        b.Property(x => x.ButtonUrl).HasMaxLength(500);
    }
}

public sealed class GalleryImageConfiguration : IEntityTypeConfiguration<GalleryImage>
{
    public void Configure(EntityTypeBuilder<GalleryImage> b)
    {
        b.Property(x => x.Title).HasMaxLength(200).IsRequired();
        b.Property(x => x.ImagePath).HasMaxLength(500).IsRequired();
        b.Property(x => x.Category).HasMaxLength(50);
    }
}

public sealed class DemoRequestConfiguration : IEntityTypeConfiguration<DemoRequest>
{
    public void Configure(EntityTypeBuilder<DemoRequest> b)
    {
        b.Property(x => x.FullName).HasMaxLength(100).IsRequired();
        b.Property(x => x.ServiceName).HasMaxLength(150).IsRequired();
        b.Property(x => x.Phone).HasMaxLength(20).IsRequired();
        b.Property(x => x.Email).HasMaxLength(150).IsRequired();
        b.Property(x => x.Message).HasMaxLength(2000);
        b.HasIndex(x => new { x.Status, x.IsDeleted, x.CreatedAt });
        b.HasMany(x => x.Replies).WithOne(r => r.DemoRequest).HasForeignKey(r => r.DemoRequestId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class DemoRequestReplyConfiguration : IEntityTypeConfiguration<DemoRequestReply>
{
    public void Configure(EntityTypeBuilder<DemoRequestReply> b)
    {
        b.Property(x => x.Subject).HasMaxLength(200).IsRequired();
        b.Property(x => x.Body).IsRequired();
        b.Property(x => x.SentByUserName).HasMaxLength(100).IsRequired();
    }
}

public sealed class SiteSettingConfiguration : IEntityTypeConfiguration<SiteSetting>
{
    public void Configure(EntityTypeBuilder<SiteSetting> b)
    {
        b.Property(x => x.Key).HasMaxLength(100).IsRequired();
        b.Property(x => x.Value).HasMaxLength(2000);
        b.Property(x => x.Description).HasMaxLength(300);
        b.HasIndex(x => x.Key).IsUnique();
    }
}

public sealed class PageConfiguration : IEntityTypeConfiguration<Page>
{
    public void Configure(EntityTypeBuilder<Page> b)
    {
        b.Property(x => x.Title).HasMaxLength(200).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(200).IsRequired();
        b.Property(x => x.Content).IsRequired();
        b.Property(x => x.MetaDescription).HasMaxLength(300);
        b.HasIndex(x => x.Slug).IsUnique();
    }
}

public sealed class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> b)
    {
        b.Property(x => x.FullName).HasMaxLength(100).IsRequired();
        b.Property(x => x.Email).HasMaxLength(150).IsRequired();
        b.Property(x => x.Phone).HasMaxLength(20);
        b.Property(x => x.Message).HasMaxLength(2000).IsRequired();
    }
}
