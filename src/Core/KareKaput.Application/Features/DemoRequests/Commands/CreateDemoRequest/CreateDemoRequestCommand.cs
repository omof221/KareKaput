using MediatR;

namespace KareKaput.Application.Features.DemoRequests.Commands.CreateDemoRequest;

public sealed record CreateDemoRequestCommand(
    string FullName,
    string ServiceName,
    string Phone,
    string Email,
    string? Message,
    bool KvkkApproved) : IRequest<int>;
