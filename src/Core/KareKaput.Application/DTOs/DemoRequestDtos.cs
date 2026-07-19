using KareKaput.Domain.Enums;

namespace KareKaput.Application.DTOs;

public sealed record DemoRequestListItemDto(int Id, string FullName, string ServiceName, string Phone, string Email, DemoRequestStatus Status, DateTime CreatedAt, int ReplyCount);

public sealed record DemoRequestReplyDto(int Id, string Subject, string Body, string SentByUserName, DateTime SentAt);

public sealed record DemoRequestDetailDto(
    int Id, string FullName, string ServiceName, string Phone, string Email, string? Message,
    bool KvkkApproved, DemoRequestStatus Status, DateTime CreatedAt, List<DemoRequestReplyDto> Replies);
