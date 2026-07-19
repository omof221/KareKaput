using FluentValidation;
using KareKaput.Application.Helpers;
using KareKaput.Application.Interfaces;
using KareKaput.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KareKaput.Application.Features.Services;

// ---------- Queries ----------

public sealed record GetActiveServicesQuery : IRequest<List<Service>>;

public sealed class GetActiveServicesQueryHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<GetActiveServicesQuery, List<Service>>
{
    public Task<List<Service>> Handle(GetActiveServicesQuery request, CancellationToken cancellationToken) =>
        cache.GetOrCreateAsync(CacheKeys.Services, () =>
            context.Services.AsNoTracking()
                .Where(s => s.IsActive && !s.IsDeleted)
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync(cancellationToken));
}

public sealed record GetAllServicesQuery : IRequest<List<Service>>;

public sealed class GetAllServicesQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllServicesQuery, List<Service>>
{
    public Task<List<Service>> Handle(GetAllServicesQuery request, CancellationToken cancellationToken) =>
        context.Services.AsNoTracking().Where(s => !s.IsDeleted).OrderBy(s => s.DisplayOrder).ToListAsync(cancellationToken);
}

public sealed record GetServiceByIdQuery(int Id) : IRequest<Service?>;

public sealed class GetServiceByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetServiceByIdQuery, Service?>
{
    public Task<Service?> Handle(GetServiceByIdQuery request, CancellationToken cancellationToken) =>
        context.Services.AsNoTracking().FirstOrDefaultAsync(s => s.Id == request.Id && !s.IsDeleted, cancellationToken);
}

// ---------- Commands ----------

public sealed record UpsertServiceCommand(int? Id, string Title, string ShortDescription, string? LongDescription,
    string? Icon, string? ImagePath, string ColorHex, int DisplayOrder, bool IsActive) : IRequest<int>;

public sealed class UpsertServiceCommandValidator : AbstractValidator<UpsertServiceCommand>
{
    public UpsertServiceCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık zorunludur.").MaximumLength(150);
        RuleFor(x => x.ShortDescription).NotEmpty().WithMessage("Kısa açıklama zorunludur.").MaximumLength(500);
        RuleFor(x => x.ColorHex).NotEmpty().Matches("^#[0-9a-fA-F]{6}$").WithMessage("Geçerli bir renk kodu girin.");
    }
}

public sealed class UpsertServiceCommandHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<UpsertServiceCommand, int>
{
    public async Task<int> Handle(UpsertServiceCommand request, CancellationToken cancellationToken)
    {
        Service entity;
        if (request.Id is > 0)
        {
            entity = await context.Services.FirstAsync(s => s.Id == request.Id && !s.IsDeleted, cancellationToken);
            entity.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            entity = new Service();
            context.Services.Add(entity);
        }

        entity.Title = request.Title;
        entity.ShortDescription = request.ShortDescription;
        entity.LongDescription = request.LongDescription;
        entity.Icon = request.Icon;
        if (request.ImagePath is not null) entity.ImagePath = request.ImagePath;
        entity.ColorHex = request.ColorHex;
        entity.DisplayOrder = request.DisplayOrder;
        entity.IsActive = request.IsActive;

        await context.SaveChangesAsync(cancellationToken);
        cache.Remove(CacheKeys.Services);
        return entity.Id;
    }
}

public sealed record DeleteServiceCommand(int Id) : IRequest<bool>;

public sealed class DeleteServiceCommandHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<DeleteServiceCommand, bool>
{
    public async Task<bool> Handle(DeleteServiceCommand request, CancellationToken cancellationToken)
    {
        var entity = await context.Services.FirstOrDefaultAsync(s => s.Id == request.Id && !s.IsDeleted, cancellationToken);
        if (entity is null) return false;
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        cache.Remove(CacheKeys.Services);
        return true;
    }
}
