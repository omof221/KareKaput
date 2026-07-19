using KareKaput.Application.DTOs;
using KareKaput.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KareKaput.Application.Features.DemoRequests.Queries.GetDemoRequestDetail;

public sealed record GetDemoRequestDetailQuery(int Id) : IRequest<DemoRequestDetailDto?>;

public sealed class GetDemoRequestDetailQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetDemoRequestDetailQuery, DemoRequestDetailDto?>
{
    public async Task<DemoRequestDetailDto?> Handle(GetDemoRequestDetailQuery request, CancellationToken cancellationToken)
    {
        return await context.DemoRequests.AsNoTracking()
            .Where(d => d.Id == request.Id && !d.IsDeleted)
            .Select(d => new DemoRequestDetailDto(
                d.Id, d.FullName, d.ServiceName, d.Phone, d.Email, d.Message, d.KvkkApproved, d.Status, d.CreatedAt,
                d.Replies.OrderByDescending(r => r.SentAt)
                    .Select(r => new DemoRequestReplyDto(r.Id, r.Subject, r.Body, r.SentByUserName, r.SentAt))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
