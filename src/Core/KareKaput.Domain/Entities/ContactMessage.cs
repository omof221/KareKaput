using KareKaput.Domain.Entities.Common;

namespace KareKaput.Domain.Entities;

public class ContactMessage : BaseEntity
{
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string? Phone { get; set; }
    public string Message { get; set; } = default!;
    public bool IsRead { get; set; }
}
