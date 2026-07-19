using KareKaput.Domain.Entities.Common;

namespace KareKaput.Domain.Entities;

public class DemoRequestReply : BaseEntity
{
    public int DemoRequestId { get; set; }
    public DemoRequest DemoRequest { get; set; } = default!;
    public string Subject { get; set; } = default!;
    public string Body { get; set; } = default!;
    public string SentByUserName { get; set; } = default!;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}
