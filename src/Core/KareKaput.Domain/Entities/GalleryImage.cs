using KareKaput.Domain.Entities.Common;

namespace KareKaput.Domain.Entities;

public class GalleryImage : BaseEntity
{
    public string Title { get; set; } = default!;
    public string ImagePath { get; set; } = default!;
    public string? Category { get; set; }      // public / admin / superadmin
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
