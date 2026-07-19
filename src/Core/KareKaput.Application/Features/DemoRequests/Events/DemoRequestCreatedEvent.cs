using MediatR;

namespace KareKaput.Application.Features.DemoRequests.Events;

public sealed record DemoRequestCreatedEvent(int DemoRequestId, string FullName, string ServiceName, string Email, string Phone) : INotification;
