using KareKaput.Domain.Entities.Common;

namespace KareKaput.Domain.Entities;

public class SliderItem : BaseEntity
{
    public string Title { get; set; } = default!;
    public string? Subtitle { get; set; }
    public string ImagePath { get; set; } = default!;
    public string? ButtonText { get; set; }
    public string? ButtonUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
