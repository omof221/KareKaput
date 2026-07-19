using KareKaput.Domain.Entities.Common;
using KareKaput.Domain.Enums;

namespace KareKaput.Domain.Entities;

public class DemoRequest : BaseEntity
{
    public string FullName { get; set; } = default!;
    public string ServiceName { get; set; } = default!;   // servis işletmesinin adı
    public string Phone { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string? Message { get; set; }
    public bool KvkkApproved { get; set; }
    public DemoRequestStatus Status { get; set; } = DemoRequestStatus.Yeni;

    public ICollection<DemoRequestReply> Replies { get; set; } = new List<DemoRequestReply>();
}
