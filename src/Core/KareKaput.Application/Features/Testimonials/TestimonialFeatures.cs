using FluentValidation;
using KareKaput.Application.Helpers;
using KareKaput.Application.Interfaces;
using KareKaput.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KareKaput.Application.Features.Testimonials;

public sealed record GetActiveTestimonialsQuery : IRequest<List<Testimonial>>;

public sealed class GetActiveTestimonialsQueryHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<GetActiveTestimonialsQuery, List<Testimonial>>
{
    public Task<List<Testimonial>> Handle(GetActiveTestimonialsQuery request, CancellationToken cancellationToken) =>
        cache.GetOrCreateAsync(CacheKeys.Testimonials, () =>
            context.Testimonials.AsNoTracking()
                .Where(t => t.IsActive && !t.IsDeleted)
                .OrderBy(t => t.DisplayOrder)
                .ToListAsync(cancellationToken));
}

public sealed record GetAllTestimonialsQuery : IRequest<List<Testimonial>>;

public sealed class GetAllTestimonialsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllTestimonialsQuery, List<Testimonial>>
{
    public Task<List<Testimonial>> Handle(GetAllTestimonialsQuery request, CancellationToken cancellationToken) =>
        context.Testimonials.AsNoTracking().Where(t => !t.IsDeleted).OrderBy(t => t.DisplayOrder).ToListAsync(cancellationToken);
}

public sealed record GetTestimonialByIdQuery(int Id) : IRequest<Testimonial?>;

public sealed class GetTestimonialByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetTestimonialByIdQuery, Testimonial?>
{
    public Task<Testimonial?> Handle(GetTestimonialByIdQuery request, CancellationToken cancellationToken) =>
        context.Testimonials.AsNoTracking().FirstOrDefaultAsync(t => t.Id == request.Id && !t.IsDeleted, cancellationToken);
}

public sealed record UpsertTestimonialCommand(int? Id, string Name, string? CompanyName, string Content, int Rating, int DisplayOrder, bool IsActive) : IRequest<int>;

public sealed class UpsertTestimonialCommandValidator : AbstractValidator<UpsertTestimonialCommand>
{
    public UpsertTestimonialCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("İsim zorunludur.").MaximumLength(100);
        RuleFor(x => x.Content).NotEmpty().WithMessage("Yorum içeriği zorunludur.").MaximumLength(1000);
        RuleFor(x => x.Rating).InclusiveBetween(1, 5).WithMessage("Puan 1-5 arasında olmalıdır.");
    }
}

public sealed class UpsertTestimonialCommandHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<UpsertTestimonialCommand, int>
{
    public async Task<int> Handle(UpsertTestimonialCommand request, CancellationToken cancellationToken)
    {
        Testimonial entity;
        if (request.Id is > 0)
        {
            entity = await context.Testimonials.FirstAsync(t => t.Id == request.Id && !t.IsDeleted, cancellationToken);
            entity.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            entity = new Testimonial();
            context.Testimonials.Add(entity);
        }

        entity.Name = request.Name;
        entity.CompanyName = request.CompanyName;
        entity.Content = request.Content;
        entity.Rating = request.Rating;
        entity.DisplayOrder = request.DisplayOrder;
        entity.IsActive = request.IsActive;

        await context.SaveChangesAsync(cancellationToken);
        cache.Remove(CacheKeys.Testimonials);
        return entity.Id;
    }
}

public sealed record DeleteTestimonialCommand(int Id) : IRequest<bool>;

public sealed class DeleteTestimonialCommandHandler(IApplicationDbContext context, ICacheService cache)
    : IRequestHandler<DeleteTestimonialCommand, bool>
{
    public async Task<bool> Handle(DeleteTestimonialCommand request, CancellationToken cancellationToken)
    {
        var entity = await context.Testimonials.FirstOrDefaultAsync(t => t.Id == request.Id && !t.IsDeleted, cancellationToken);
        if (entity is null) return false;
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        cache.Remove(CacheKeys.Testimonials);
        return true;
    }
}
