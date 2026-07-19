namespace KareKaput.Application.Helpers;

public static class CacheKeys
{
    public const string PublicPrefix = "public:";
    public const string Services = "public:services";
    public const string Faqs = "public:faqs";
    public const string Testimonials = "public:testimonials";
    public const string Sliders = "public:sliders";
    public const string Gallery = "public:gallery";
    public const string Settings = "public:settings";
    public static string Page(string slug) => $"public:page:{slug}";
}
