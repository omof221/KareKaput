using FluentValidation;
using KareKaput.Application.Helpers;
using KareKaput.Application.Interfaces;
using KareKaput.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KareKaput.Application.Features.Pages;

public sealed record GetPageBySlugQuery(string Slug) : IRequest<Page?>;

public sealed class GetPageBySlugQueryHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<GetPageBySlugQuery, Page?>
{
    public Task<Page?> Handle(GetPageBySlugQuery request, CancellationToken cancellationToken) =>
        cache.GetOrCreateAsync(CacheKeys.Page(request.Slug), () =>
            context.Pages.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Slug == request.Slug && p.IsActive && !p.IsDeleted, cancellationToken));
}

public sealed record GetAllPagesQuery : IRequest<List<Page>>;

public sealed class GetAllPagesQueryHandler(IApplicationDbContext context) : IRequestHandler<GetAllPagesQuery, List<Page>>
{
    public Task<List<Page>> Handle(GetAllPagesQuery request, CancellationToken cancellationToken) =>
        context.Pages.AsNoTracking().Where(p => !p.IsDeleted).OrderBy(p => p.Title).ToListAsync(cancellationToken);
}

public sealed record GetPageByIdQuery(int Id) : IRequest<Page?>;

public sealed class GetPageByIdQueryHandler(IApplicationDbContext context) : IRequestHandler<GetPageByIdQuery, Page?>
{
    public Task<Page?> Handle(GetPageByIdQuery request, CancellationToken cancellationToken) =>
        context.Pages.AsNoTracking().FirstOrDefaultAsync(p => p.Id == request.Id && !p.IsDeleted, cancellationToken);
}

public sealed record UpsertPageCommand(int? Id, string Title, string Slug, string Content, string? MetaDescription, bool IsActive) : IRequest<int>;

public sealed class UpsertPageCommandValidator : AbstractValidator<UpsertPageCommand>
{
    public UpsertPageCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık zorunludur.").MaximumLength(200);
        RuleFor(x => x.Slug).NotEmpty().WithMessage("URL (slug) zorunludur.").MaximumLength(200)
            .Matches("^[a-z0-9-]+$").WithMessage("Slug yalnız küçük harf, rakam ve tire içerebilir.");
        RuleFor(x => x.Content).NotEmpty().WithMessage("İçerik zorunludur.");
        RuleFor(x => x.MetaDescription).MaximumLength(300);
    }
}

public sealed class UpsertPageCommandHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<UpsertPageCommand, int>
{
    public async Task<int> Handle(UpsertPageCommand request, CancellationToken cancellationToken)
    {
        Page entity;
        if (request.Id is > 0)
        {
            entity = await context.Pages.FirstAsync(p => p.Id == request.Id && !p.IsDeleted, cancellationToken);
            cache.Remove(CacheKeys.Page(entity.Slug));
            entity.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            entity = new Page();
            context.Pages.Add(entity);
        }

        entity.Title = request.Title;
        entity.Slug = request.Slug;
        entity.Content = request.Content;
        entity.MetaDescription = request.MetaDescription;
        entity.IsActive = request.IsActive;

        await context.SaveChangesAsync(cancellationToken);
        cache.Remove(CacheKeys.Page(request.Slug));
        return entity.Id;
    }
}

public sealed record DeletePageCommand(int Id) : IRequest<bool>;

public sealed class DeletePageCommandHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<DeletePageCommand, bool>
{
    public async Task<bool> Handle(DeletePageCommand request, CancellationToken cancellationToken)
    {
        var entity = await context.Pages.FirstOrDefaultAsync(p => p.Id == request.Id && !p.IsDeleted, cancellationToken);
        if (entity is null) return false;
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        cache.Remove(CacheKeys.Page(entity.Slug));
        return true;
    }
}
