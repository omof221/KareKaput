using System.Text.RegularExpressions;
using KareKaput.Application.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace KareKaput.Infrastructure.Providers;

public sealed class SmtpSettings
{
    public string Host { get; set; } = default!;
    public int Port { get; set; } = 587;
    public string UserName { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string FromAddress { get; set; } = default!;
    public string FromName { get; set; } = "KareKaput";
    public bool UseSsl { get; set; }
}

public sealed partial class SmtpEmailProvider(IOptions<SmtpSettings> options) : IEmailService
{
    public async Task SendAsync(string to, string subject, string htmlBody, EmailOptions? emailOptions = null, CancellationToken cancellationToken = default)
    {
        var settings = options.Value;

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(settings.FromName, settings.FromAddress));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;

        // Reply-To: spam ihtimalini azaltır ve müşteri cevabı doğru adrese gider.
        var replyTo = string.IsNullOrWhiteSpace(emailOptions?.ReplyTo) ? settings.FromAddress : emailOptions.ReplyTo;
        if (!string.IsNullOrWhiteSpace(replyTo))
            message.ReplyTo.Add(MailboxAddress.Parse(replyTo));

        var builder = new BodyBuilder
        {
            HtmlBody = htmlBody,
            // Düz metin alternatifi (multipart/alternative) — spam filtreleri için önemli.
            TextBody = HtmlToPlainText(htmlBody)
        };

        // Alt logo: inline (cid) gömülür; istemcilerde "resimleri göster" gerektirmeden görünür.
        if (!string.IsNullOrWhiteSpace(emailOptions?.InlineLogoPath) && File.Exists(emailOptions.InlineLogoPath))
        {
            var logo = builder.LinkedResources.Add(emailOptions.InlineLogoPath);
            logo.ContentId = "kklogo";
        }

        // Ekler (tanıtım broşürü vb.)
        if (emailOptions?.AttachmentPaths is { Count: > 0 } paths)
        {
            foreach (var path in paths)
                if (File.Exists(path))
                    await builder.Attachments.AddAsync(path, cancellationToken);
        }

        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(settings.Host, settings.Port,
            settings.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls, cancellationToken);
        await client.AuthenticateAsync(settings.UserName, settings.Password, cancellationToken);
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }

    /// <summary>HTML gövdeden okunabilir düz metin üretir (spam skoru için text/plain parçası).</summary>
    private static string HtmlToPlainText(string html)
    {
        var text = LineBreakRegex().Replace(html, "\n");
        text = BlockCloseRegex().Replace(text, "\n");
        text = TagRegex().Replace(text, string.Empty);
        text = System.Net.WebUtility.HtmlDecode(text);
        text = SpacesRegex().Replace(text, " ");
        text = MultiNewlineRegex().Replace(text, "\n\n");
        return text.Trim();
    }

    [GeneratedRegex("<(br|BR)\\s*/?>")]
    private static partial Regex LineBreakRegex();

    [GeneratedRegex("</(p|div|tr|h[1-6])>", RegexOptions.IgnoreCase)]
    private static partial Regex BlockCloseRegex();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex TagRegex();

    [GeneratedRegex("[ \\t]+")]
    private static partial Regex SpacesRegex();

    [GeneratedRegex("\\n\\s*\\n\\s*\\n+")]
    private static partial Regex MultiNewlineRegex();
}
