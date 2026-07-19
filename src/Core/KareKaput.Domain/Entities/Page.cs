using KareKaput.Domain.Entities.Common;

namespace KareKaput.Domain.Entities;

public class Page : BaseEntity
{
    public string Title { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public string Content { get; set; } = default!;   // HTML
    public string? MetaDescription { get; set; }
    public bool IsActive { get; set; } = true;
}
