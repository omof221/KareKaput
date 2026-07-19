using KareKaput.Domain.Configurations;
using KareKaput.Domain.Entities;
using KareKaput.Persistence.MsSql.Contexts;
using KareKaput.Persistence.MsSql.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KareKaput.Persistence.MsSql.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<KareKaputDbContext>();
        await context.Database.MigrateAsync();

        await SeedIdentityAsync(scope.ServiceProvider);
        await SeedSettingsAsync(context);
        await SeedContentAsync(context);
    }

    private static async Task SeedIdentityAsync(IServiceProvider sp)
    {
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<AppUser>>();
        var config = sp.GetRequiredService<IConfiguration>();

        if (!await roleManager.RoleExistsAsync("Admin"))
            await roleManager.CreateAsync(new IdentityRole("Admin"));

        var adminEmail = config["Seed:AdminEmail"] ?? "admin@karekaput.com";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                DisplayName = "Site Yöneticisi"
            };
            var result = await userManager.CreateAsync(admin, config["Seed:AdminPassword"] ?? "KareKaput.2026!");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }
    }

    private static async Task SeedSettingsAsync(KareKaputDbContext context)
    {
        if (await context.SiteSettings.AnyAsync()) return;

        context.SiteSettings.AddRange(
            new SiteSetting { Key = SiteSettingKeys.Phone, Value = "+90 252 000 00 00", Description = "Telefon" },
            new SiteSetting { Key = SiteSettingKeys.Email, Value = "hello@tekqr.com", Description = "E-posta" },
            new SiteSetting { Key = SiteSettingKeys.WhatsApp, Value = "902520000000", Description = "WhatsApp numarası (uluslararası format)" },
            new SiteSetting { Key = SiteSettingKeys.Address, Value = "Karaburun Sanayi Sit. 523. Sk No 24, Ortaca / Muğla", Description = "Adres" },
            new SiteSetting { Key = SiteSettingKeys.AdminNotifyEmail, Value = "omeryasar745@gmail.com", Description = "Demo talebi bildirimlerinin gideceği e-posta" },
            new SiteSetting { Key = SiteSettingKeys.InstagramUrl, Value = "", Description = "Instagram adresi" },
            new SiteSetting { Key = SiteSettingKeys.MetaDescription, Value = "KareKaput — QR kodlu oto servis takip sistemi. Araç geçmişi, servis kaydı, otomatik SMS hatırlatma ve entegre muhasebe tek platformda.", Description = "Varsayılan meta açıklama" });

        await context.SaveChangesAsync();
    }

    private static async Task SeedContentAsync(KareKaputDbContext context)
    {
        if (!await context.Services.AnyAsync())
        {
            context.Services.AddRange(
                new Service { Title = "QR & Araç Takibi", ShortDescription = "QR havuzu, toplu üretim ve PDF indirme, kameradan tara & ata, araç yönetimi — her araç için kalıcı dijital kimlik.", Icon = "bi-qr-code-scan", ColorHex = "#0d6efd", DisplayOrder = 1, LongDescription = "QR Havuzu ile boş kodlar toplu üretilir, etiket baskısı için PDF olarak indirilir. Kameradan tarama ile araç-QR eşleştirmesi saniyeler içinde yapılır. Plaka, marka, model ve sahip bilgisiyle her araç sisteme kaydedilir." },
                new Service { Title = "Servis Operasyonu", ShortDescription = "Parça, işçilik, fotoğraf/ses/video belgeli servis kaydı; iş emri, yağ değişimi, vize takibi ve borç yönetimi.", Icon = "bi-wrench-adjustable", ColorHex = "#198754", DisplayOrder = 2, LongDescription = "Detaylı servis kaydı: parça listesi, işçilik, fotoğraf/ses/video belgeleme. İş emri yönetimi, KM ve tarih bazlı yağ değişim takibi, yıllık vize/muayene hatırlatması, tahsilat-borç takibi ve araç bazlı birleşik geçmiş (timeline)." },
                new Service { Title = "Bildirim & Hatırlatıcılar", ShortDescription = "3 farklı tarihte otomatik borç hatırlatma, yağ değişim önerisi, Netgsm SMS + SMTP e-posta çift entegrasyon.", Icon = "bi-bell", ColorHex = "#fd7e14", DisplayOrder = 3, LongDescription = "DebtReminderService 6 saatte bir tarama yapar; borç hatırlatmaları 3 farklı tarihte otomatik gönderilir. Yağ değişim önerileri SMS + E-posta ile iletilir. Site genelinde ayarlanabilir bildirim kanalı ve tüm gönderimlerin logları tutulur." },
                new Service { Title = "Muhasebe & Finans", ShortDescription = "Giderler, gelirler, tekrarlayan giderler, bordro ve kar-zarar — dönem filtreleri, PDF + Excel export.", Icon = "bi-graph-up-arrow", ColorHex = "#dc3545", DisplayOrder = 4, LongDescription = "5 alt modül: Personel/Genel kategorili giderler, servis dışı gelirler, otomatik aylık üretilen tekrarlayan giderler (kira, fatura), brüt/net/SGK/mesai/avans bordro ve aylık/3 aylık/yıllık kar-zarar raporu. Tüm ekranlarda dönem filtreleri, PDF + Excel export ve rapor mail gönderimi." },
                new Service { Title = "Müşteri Portalı", ShortDescription = "Müşteri QR okutur; servis geçmişi, fotoğraflar, faturalar ve yağ değişim durumu — uygulama indirmeden.", Icon = "bi-phone", ColorHex = "#0d6efd", DisplayOrder = 5, LongDescription = "QR okutulunca müşteri kendi aracının sayfasını görür: servis geçmişi, fotoğraflar, faturalar, yağ değişim durumu. Uygulama indirme gerekmez — mobil öncelikli responsive web. Randevu alma formu ve fiş/servis detayı görüntüleme dahildir." },
                new Service { Title = "Yönetim & Roller", ShortDescription = "Admin/Çırak rol sistemi, SüperAdmin katmanı, giriş logları, audit log, yedekleme ve çöp kutusu.", Icon = "bi-shield-lock", ColorHex = "#6f42c1", DisplayOrder = 6, LongDescription = "Admin/Çırak rol sistemi (çırak için kısıtlı sidebar). SüperAdmin katmanı: kullanıcılar, güvenlik, markalama, runtime config, katalog, analitik, sistem sağlığı, audit log, yedekleme, bildirim merkezi, izinler ve API anahtarları. Son admin koruması ve soft delete çöp kutusu." });
        }

        if (!await context.Faqs.AnyAsync())
        {
            context.Faqs.AddRange(
                new Faq { Question = "Müşterilerimin uygulama indirmesi gerekiyor mu?", Answer = "Hayır. Müşteriniz aracındaki QR kodu telefon kamerasıyla okutur ve kendi aracının sayfasını tarayıcıda anında görür. Hiçbir uygulama indirme veya üyelik gerekmez.", DisplayOrder = 1 },
                new Faq { Question = "KareKaput'u kullanmak için teknik bilgi gerekir mi?", Answer = "Hayır. Sistem %100 Türkçe ve kullanım kolaylığı öncelikli tasarlandı. Çırak rolündeki bir kullanıcı bile QR tarayıp fotoğraflı servis kaydını dakikalar içinde girebilir.", DisplayOrder = 2 },
                new Faq { Question = "Borç hatırlatmalarını kim gönderiyor?", Answer = "Sistem. Background servisler 6 saatte bir tarama yapar ve 3 farklı tarihte otomatik SMS + e-posta hatırlatması gönderir. İnsan müdahalesi gerekmez.", DisplayOrder = 3 },
                new Faq { Question = "Verilerim güvende mi?", Answer = "Evet. Rol bazlı yetkilendirme, HttpOnly cookie oturumları, tüm formlarda AntiForgery koruması, PBKDF2 parola hash ve TLS şifreleme kullanılır. Giriş logları tutulur ve otomatik yedekleme yapılır.", DisplayOrder = 4 },
                new Faq { Question = "Muhasebe raporlarını dışarı aktarabilir miyim?", Answer = "Evet. Kar-zarar, gider, gelir ve bordro ekranlarının tümünde PDF ve Excel export bulunur; raporları doğrudan e-posta ile muhasebecinize de gönderebilirsiniz.", DisplayOrder = 5 },
                new Faq { Question = "Fiyatlandırma nasıl?", Answer = "KareKaput kurulum bazlı satılır ve ihtiyacınıza göre yapılandırılır. Fiyat bilgisi için demo talebi bırakın veya WhatsApp üzerinden bize ulaşın.", DisplayOrder = 6 });
        }

        if (!await context.Testimonials.AnyAsync())
        {
            context.Testimonials.Add(new Testimonial
            {
                Name = "Oto Motor Teknolojileri",
                CompanyName = "Ortaca / Muğla",
                Content = "KareKaput bir vaat değil, çalışan bir sistem. Tüm operasyonumuzu — QR havuzu, servis kayıtları, muhasebe ve müşteri portalıyla — KareKaput üzerinde yönetiyoruz.",
                Rating = 5,
                DisplayOrder = 1
            });
        }

        if (!await context.Pages.AnyAsync())
        {
            context.Pages.Add(new Page
            {
                Title = "KVKK Aydınlatma Metni",
                Slug = "kvkk",
                MetaDescription = "KareKaput KVKK aydınlatma metni ve gizlilik politikası.",
                Content = """
                    <h2>Kişisel Verilerin Korunması</h2>
                    <p>Yıldırım Motor Teknolojileri olarak, 6698 sayılı Kişisel Verilerin Korunması Kanunu ("KVKK") kapsamında, veri sorumlusu sıfatıyla kişisel verilerinizi işlemekteyiz.</p>
                    <h3>İşlenen Veriler</h3>
                    <p>Demo talep ve iletişim formları aracılığıyla paylaştığınız ad-soyad, telefon, e-posta ve işletme bilgileri; yalnızca talebinize dönüş yapmak ve ürün tanıtımı amacıyla işlenir.</p>
                    <h3>Haklarınız</h3>
                    <p>KVKK'nın 11. maddesi kapsamındaki haklarınızı kullanmak için bize iletişim sayfasındaki kanallardan ulaşabilirsiniz.</p>
                    """
            });
        }

        await context.SaveChangesAsync();
    }
}
