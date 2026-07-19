using FluentValidation;
using KareKaput.Application.Helpers;
using KareKaput.Application.Interfaces;
using KareKaput.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KareKaput.Application.Features.Sliders;

public sealed record GetActiveSlidersQuery : IRequest<List<SliderItem>>;

public sealed class GetActiveSlidersQueryHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<GetActiveSlidersQuery, List<SliderItem>>
{
    public Task<List<SliderItem>> Handle(GetActiveSlidersQuery request, CancellationToken cancellationToken) =>
        cache.GetOrCreateAsync(CacheKeys.Sliders, () =>
            context.SliderItems.AsNoTracking()
                .Where(s => s.IsActive && !s.IsDeleted)
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync(cancellationToken));
}

public sealed record GetAllSlidersQuery : IRequest<List<SliderItem>>;

public sealed class GetAllSlidersQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllSlidersQuery, List<SliderItem>>
{
    public Task<List<SliderItem>> Handle(GetAllSlidersQuery request, CancellationToken cancellationToken) =>
        context.SliderItems.AsNoTracking().Where(s => !s.IsDeleted).OrderBy(s => s.DisplayOrder).ToListAsync(cancellationToken);
}

public sealed record GetSliderByIdQuery(int Id) : IRequest<SliderItem?>;

public sealed class GetSliderByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetSliderByIdQuery, SliderItem?>
{
    public Task<SliderItem?> Handle(GetSliderByIdQuery request, CancellationToken cancellationToken) =>
        context.SliderItems.AsNoTracking().FirstOrDefaultAsync(s => s.Id == request.Id && !s.IsDeleted, cancellationToken);
}

public sealed record UpsertSliderCommand(int? Id, string Title, string? Subtitle, string? ImagePath, string? ButtonText, string? ButtonUrl, int DisplayOrder, bool IsActive) : IRequest<int>;

public sealed class UpsertSliderCommandValidator : AbstractValidator<UpsertSliderCommand>
{
    public UpsertSliderCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık zorunludur.").MaximumLength(200);
        RuleFor(x => x.ImagePath).NotEmpty().WithMessage("Görsel zorunludur.").When(x => x.Id is null or 0);
    }
}

public sealed class UpsertSliderCommandHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<UpsertSliderCommand, int>
{
    public async Task<int> Handle(UpsertSliderCommand request, CancellationToken cancellationToken)
    {
        SliderItem entity;
        if (request.Id is > 0)
        {
            entity = await context.SliderItems.FirstAsync(s => s.Id == request.Id && !s.IsDeleted, cancellationToken);
            entity.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            entity = new SliderItem();
            context.SliderItems.Add(entity);
        }

        entity.Title = request.Title;
        entity.Subtitle = request.Subtitle;
        if (!string.IsNullOrEmpty(request.ImagePath)) entity.ImagePath = request.ImagePath;
        entity.ButtonText = request.ButtonText;
        entity.ButtonUrl = request.ButtonUrl;
        entity.DisplayOrder = request.DisplayOrder;
        entity.IsActive = request.IsActive;

        await context.SaveChangesAsync(cancellationToken);
        cache.Remove(CacheKeys.Sliders);
        return entity.Id;
    }
}

public sealed record DeleteSliderCommand(int Id) : IRequest<bool>;

public sealed class DeleteSliderCommandHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<DeleteSliderCommand, bool>
{
    public async Task<bool> Handle(DeleteSliderCommand request, CancellationToken cancellationToken)
    {
        var entity = await context.SliderItems.FirstOrDefaultAsync(s => s.Id == request.Id && !s.IsDeleted, cancellationToken);
        if (entity is null) return false;
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        cache.Remove(CacheKeys.Sliders);
        return true;
    }
}
