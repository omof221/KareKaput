using FluentValidation;
using KareKaput.Application.Helpers;
using KareKaput.Application.Interfaces;
using KareKaput.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KareKaput.Application.Features.Gallery;

public sealed record GetActiveGalleryImagesQuery(string? Category = null) : IRequest<List<GalleryImage>>;

public sealed class GetActiveGalleryImagesQueryHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<GetActiveGalleryImagesQuery, List<GalleryImage>>
{
    public async Task<List<GalleryImage>> Handle(GetActiveGalleryImagesQuery request, CancellationToken cancellationToken)
    {
        var all = await cache.GetOrCreateAsync(CacheKeys.Gallery, () =>
            context.GalleryImages.AsNoTracking()
                .Where(g => g.IsActive && !g.IsDeleted)
                .OrderBy(g => g.DisplayOrder)
                .ToListAsync(cancellationToken));

        return string.IsNullOrEmpty(request.Category)
            ? all
            : all.Where(g => g.Category == request.Category).ToList();
    }
}

public sealed record GetAllGalleryImagesQuery : IRequest<List<GalleryImage>>;

public sealed class GetAllGalleryImagesQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllGalleryImagesQuery, List<GalleryImage>>
{
    public Task<List<GalleryImage>> Handle(GetAllGalleryImagesQuery request, CancellationToken cancellationToken) =>
        context.GalleryImages.AsNoTracking().Where(g => !g.IsDeleted).OrderBy(g => g.DisplayOrder).ToListAsync(cancellationToken);
}

public sealed record CreateGalleryImageCommand(string Title, string ImagePath, string? Category, int DisplayOrder) : IRequest<int>;

public sealed class CreateGalleryImageCommandValidator : AbstractValidator<CreateGalleryImageCommand>
{
    public CreateGalleryImageCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık zorunludur.").MaximumLength(200);
        RuleFor(x => x.ImagePath).NotEmpty().WithMessage("Görsel zorunludur.");
    }
}

public sealed class CreateGalleryImageCommandHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<CreateGalleryImageCommand, int>
{
    public async Task<int> Handle(CreateGalleryImageCommand request, CancellationToken cancellationToken)
    {
        var entity = new GalleryImage
        {
            Title = request.Title,
            ImagePath = request.ImagePath,
            Category = request.Category,
            DisplayOrder = request.DisplayOrder
        };
        context.GalleryImages.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
        cache.Remove(CacheKeys.Gallery);
        return entity.Id;
    }
}

public sealed record DeleteGalleryImageCommand(int Id) : IRequest<bool>;

public sealed class DeleteGalleryImageCommandHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<DeleteGalleryImageCommand, bool>
{
    public async Task<bool> Handle(DeleteGalleryImageCommand request, CancellationToken cancellationToken)
    {
        var entity = await context.GalleryImages.FirstOrDefaultAsync(g => g.Id == request.Id && !g.IsDeleted, cancellationToken);
        if (entity is null) return false;
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        cache.Remove(CacheKeys.Gallery);
        return true;
    }
}
