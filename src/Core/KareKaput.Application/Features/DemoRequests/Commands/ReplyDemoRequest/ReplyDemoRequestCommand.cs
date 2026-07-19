using MediatR;

namespace KareKaput.Application.Features.DemoRequests.Commands.ReplyDemoRequest;

public sealed record ReplyDemoRequestCommand(
    int DemoRequestId,
    string Subject,
    string Body,
    string SentByUserName,
    bool IncludeBrochure = false,
    string? BrochureAbsolutePath = null,
    string? LogoAbsolutePath = null) : IRequest<bool>;
