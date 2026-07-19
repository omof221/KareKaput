using KareKaput.Application.Features.DemoRequests.Events;
using KareKaput.Application.Interfaces;
using KareKaput.Domain.Entities;
using MediatR;

namespace KareKaput.Application.Features.DemoRequests.Commands.CreateDemoRequest;

public sealed class CreateDemoRequestCommandHandler(IApplicationDbContext context, IPublisher publisher)
    : IRequestHandler<CreateDemoRequestCommand, int>
{
    public async Task<int> Handle(CreateDemoRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = new DemoRequest
        {
            FullName = request.FullName.Trim(),
            ServiceName = request.ServiceName.Trim(),
            Phone = request.Phone.Trim(),
            Email = request.Email.Trim(),
            Message = request.Message?.Trim(),
            KvkkApproved = request.KvkkApproved
        };

        context.DemoRequests.Add(entity);
        await context.SaveChangesAsync(cancellationToken);

        await publisher.Publish(new DemoRequestCreatedEvent(entity.Id, entity.FullName, entity.ServiceName, entity.Email, entity.Phone), cancellationToken);

        return entity.Id;
    }
}
