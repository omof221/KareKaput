using KareKaput.Domain.Entities.Common;

namespace KareKaput.Domain.Entities;

public class SiteSetting : BaseEntity
{
    public string Key { get; set; } = default!;
    public string? Value { get; set; }
    public string? Description { get; set; }
}
