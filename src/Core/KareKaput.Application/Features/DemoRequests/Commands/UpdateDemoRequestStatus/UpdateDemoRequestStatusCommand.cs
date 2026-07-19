using KareKaput.Application.Interfaces;
using KareKaput.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KareKaput.Application.Features.DemoRequests.Commands.UpdateDemoRequestStatus;

public sealed record UpdateDemoRequestStatusCommand(int Id, DemoRequestStatus Status) : IRequest<bool>;

public sealed class UpdateDemoRequestStatusCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateDemoRequestStatusCommand, bool>
{
    public async Task<bool> Handle(UpdateDemoRequestStatusCommand request, CancellationToken cancellationToken)
    {
        var entity = await context.DemoRequests.FirstOrDefaultAsync(d => d.Id == request.Id && !d.IsDeleted, cancellationToken);
        if (entity is null) return false;

        entity.Status = request.Status;
        entity.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
