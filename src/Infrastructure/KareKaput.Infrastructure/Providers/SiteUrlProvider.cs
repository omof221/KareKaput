using KareKaput.Application.Providers;
using Microsoft.Extensions.Configuration;

namespace KareKaput.Infrastructure.Providers;

public sealed class SiteUrlProvider(IConfiguration configuration) : ISiteUrlProvider
{
    public string Combine(string relativePath)
    {
        var baseUrl = configuration["Site:BaseUrl"]?.TrimEnd('/') ?? "https://localhost:5001";
        return baseUrl + (relativePath.StartsWith('/') ? relativePath : "/" + relativePath);
    }
}
