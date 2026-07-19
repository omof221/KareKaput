using KareKaput.Application.Helpers;
using KareKaput.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KareKaput.Application.Features.SiteSettings;

public sealed record GetSiteSettingsQuery : IRequest<Dictionary<string, string?>>;

public sealed class GetSiteSettingsQueryHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<GetSiteSettingsQuery, Dictionary<string, string?>>
{
    public Task<Dictionary<string, string?>> Handle(GetSiteSettingsQuery request, CancellationToken cancellationToken) =>
        cache.GetOrCreateAsync(CacheKeys.Settings, async () =>
            await context.SiteSettings.AsNoTracking()
                .Where(s => !s.IsDeleted)
                .ToDictionaryAsync(s => s.Key, s => s.Value, cancellationToken));
}

public sealed record UpdateSiteSettingsCommand(Dictionary<string, string?> Settings) : IRequest<bool>;

public sealed class UpdateSiteSettingsCommandHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<UpdateSiteSettingsCommand, bool>
{
    public async Task<bool> Handle(UpdateSiteSettingsCommand request, CancellationToken cancellationToken)
    {
        var keys = request.Settings.Keys.ToList();
        var existing = await context.SiteSettings.Where(s => keys.Contains(s.Key)).ToListAsync(cancellationToken);

        foreach (var (key, value) in request.Settings)
        {
            var setting = existing.FirstOrDefault(s => s.Key == key);
            if (setting is null)
            {
                context.SiteSettings.Add(new Domain.Entities.SiteSetting { Key = key, Value = value });
            }
            else
            {
                setting.Value = value;
                setting.UpdatedAt = DateTime.UtcNow;
            }
        }

        await context.SaveChangesAsync(cancellationToken);
        cache.Remove(CacheKeys.Settings);
        return true;
    }
}
