using KareKaput.Domain.Entities.Common;

namespace KareKaput.Domain.Entities;

public class Faq : BaseEntity
{
    public string Question { get; set; } = default!;
    public string Answer { get; set; } = default!;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
