namespace KareKaput.Application.Interfaces;

/// <summary>E-posta gönderim seçenekleri (ek dosya, inline logo, reply-to).</summary>
public sealed class EmailOptions
{
    /// <summary>Yanıtların gideceği adres. Boşsa gönderenin adresi kullanılır.</summary>
    public string? ReplyTo { get; init; }

    /// <summary>Mailin içine gömülecek logonun FİZİKSEL yolu. HTML'de <c>cid:kklogo</c> ile referans verilir.</summary>
    public string? InlineLogoPath { get; init; }

    /// <summary>Eklenecek dosyaların FİZİKSEL yolları (ör. tanıtım broşürü PDF).</summary>
    public IReadOnlyList<string>? AttachmentPaths { get; init; }
}

public interface IEmailService
{
    Task SendAsync(string to, string subject, string htmlBody, EmailOptions? options = null, CancellationToken cancellationToken = default);
}
