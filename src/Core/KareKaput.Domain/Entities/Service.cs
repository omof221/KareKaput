using KareKaput.Domain.Entities.Common;

namespace KareKaput.Domain.Entities;

/// <summary>Özellik/hizmet kartı (6 ana kategori ve alt modüller).</summary>
public class Service : BaseEntity
{
    public string Title { get; set; } = default!;
    public string ShortDescription { get; set; } = default!;
    public string? LongDescription { get; set; }
    public string? Icon { get; set; }          // bootstrap-icons sınıf adı
    public string? ImagePath { get; set; }     // ekran görüntüsü
    public string ColorHex { get; set; } = "#0d6efd";
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
