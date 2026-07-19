namespace KareKaput.Application.Providers;

/// <summary>Sitenin dış (public) taban adresini üretir; mail içi linklerde kullanılır.</summary>
public interface ISiteUrlProvider
{
    string Combine(string relativePath);
}
