using KareKaput.Domain.Entities.Common;

namespace KareKaput.Domain.Entities;

public class Testimonial : BaseEntity
{
    public string Name { get; set; } = default!;
    public string? CompanyName { get; set; }
    public string Content { get; set; } = default!;
    public int Rating { get; set; } = 5;
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
}
