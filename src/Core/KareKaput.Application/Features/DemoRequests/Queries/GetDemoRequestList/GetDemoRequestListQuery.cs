using KareKaput.Application.DTOs;
using KareKaput.Application.Interfaces;
using KareKaput.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KareKaput.Application.Features.DemoRequests.Queries.GetDemoRequestList;

public sealed record GetDemoRequestListQuery(DemoRequestStatus? Status = null) : IRequest<List<DemoRequestListItemDto>>;

public sealed class GetDemoRequestListQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetDemoRequestListQuery, List<DemoRequestListItemDto>>
{
    public async Task<List<DemoRequestListItemDto>> Handle(GetDemoRequestListQuery request, CancellationToken cancellationToken)
    {
        var query = context.DemoRequests.AsNoTracking().Where(d => !d.IsDeleted);

        if (request.Status.HasValue)
            query = query.Where(d => d.Status == request.Status.Value);

        return await query
            .OrderByDescending(d => d.CreatedAt)
            .Select(d => new DemoRequestListItemDto(d.Id, d.FullName, d.ServiceName, d.Phone, d.Email, d.Status, d.CreatedAt, d.Replies.Count))
            .ToListAsync(cancellationToken);
    }
}
