using FluentValidation;
using KareKaput.Application.Helpers;
using KareKaput.Application.Interfaces;
using KareKaput.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KareKaput.Application.Features.Faqs;

public sealed record GetActiveFaqsQuery : IRequest<List<Faq>>;

public sealed class GetActiveFaqsQueryHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<GetActiveFaqsQuery, List<Faq>>
{
    public Task<List<Faq>> Handle(GetActiveFaqsQuery request, CancellationToken cancellationToken) =>
        cache.GetOrCreateAsync(CacheKeys.Faqs, () =>
            context.Faqs.AsNoTracking()
                .Where(f => f.IsActive && !f.IsDeleted)
                .OrderBy(f => f.DisplayOrder)
                .ToListAsync(cancellationToken));
}

public sealed record GetAllFaqsQuery : IRequest<List<Faq>>;

public sealed class GetAllFaqsQueryHandler(IApplicationDbContext context) : IRequestHandler<GetAllFaqsQuery, List<Faq>>
{
    public Task<List<Faq>> Handle(GetAllFaqsQuery request, CancellationToken cancellationToken) =>
        context.Faqs.AsNoTracking().Where(f => !f.IsDeleted).OrderBy(f => f.DisplayOrder).ToListAsync(cancellationToken);
}

public sealed record GetFaqByIdQuery(int Id) : IRequest<Faq?>;

public sealed class GetFaqByIdQueryHandler(IApplicationDbContext context) : IRequestHandler<GetFaqByIdQuery, Faq?>
{
    public Task<Faq?> Handle(GetFaqByIdQuery request, CancellationToken cancellationToken) =>
        context.Faqs.AsNoTracking().FirstOrDefaultAsync(f => f.Id == request.Id && !f.IsDeleted, cancellationToken);
}

public sealed record UpsertFaqCommand(int? Id, string Question, string Answer, int DisplayOrder, bool IsActive) : IRequest<int>;

public sealed class UpsertFaqCommandValidator : AbstractValidator<UpsertFaqCommand>
{
    public UpsertFaqCommandValidator()
    {
        RuleFor(x => x.Question).NotEmpty().WithMessage("Soru zorunludur.").MaximumLength(300);
        RuleFor(x => x.Answer).NotEmpty().WithMessage("Cevap zorunludur.");
    }
}

public sealed class UpsertFaqCommandHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<UpsertFaqCommand, int>
{
    public async Task<int> Handle(UpsertFaqCommand request, CancellationToken cancellationToken)
    {
        Faq entity;
        if (request.Id is > 0)
        {
            entity = await context.Faqs.FirstAsync(f => f.Id == request.Id && !f.IsDeleted, cancellationToken);
            entity.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            entity = new Faq();
            context.Faqs.Add(entity);
        }

        entity.Question = request.Question;
        entity.Answer = request.Answer;
        entity.DisplayOrder = request.DisplayOrder;
        entity.IsActive = request.IsActive;

        await context.SaveChangesAsync(cancellationToken);
        cache.Remove(CacheKeys.Faqs);
        return entity.Id;
    }
}

public sealed record DeleteFaqCommand(int Id) : IRequest<bool>;

public sealed class DeleteFaqCommandHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<DeleteFaqCommand, bool>
{
    public async Task<bool> Handle(DeleteFaqCommand request, CancellationToken cancellationToken)
    {
        var entity = await context.Faqs.FirstOrDefaultAsync(f => f.Id == request.Id && !f.IsDeleted, cancellationToken);
        if (entity is null) return false;
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        cache.Remove(CacheKeys.Faqs);
        return true;
    }
}
