using FluentValidation;
using KareKaput.Application.Interfaces;
using KareKaput.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KareKaput.Application.Features.ContactMessages;

public sealed record CreateContactMessageCommand(string FullName, string Email, string? Phone, string Message) : IRequest<int>;

public sealed class CreateContactMessageCommandValidator : AbstractValidator<CreateContactMessageCommand>
{
    public CreateContactMessageCommandValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().WithMessage("Ad Soyad zorunludur.").MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().WithMessage("E-posta zorunludur.").EmailAddress().WithMessage("Geçerli bir e-posta girin.");
        RuleFor(x => x.Message).NotEmpty().WithMessage("Mesaj zorunludur.").MaximumLength(2000);
    }
}

public sealed class CreateContactMessageCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateContactMessageCommand, int>
{
    public async Task<int> Handle(CreateContactMessageCommand request, CancellationToken cancellationToken)
    {
        var entity = new ContactMessage
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone?.Trim(),
            Message = request.Message.Trim()
        };
        context.ContactMessages.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}

public sealed record GetContactMessagesQuery : IRequest<List<ContactMessage>>;

public sealed class GetContactMessagesQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetContactMessagesQuery, List<ContactMessage>>
{
    public Task<List<ContactMessage>> Handle(GetContactMessagesQuery request, CancellationToken cancellationToken) =>
        context.ContactMessages.AsNoTracking().Where(m => !m.IsDeleted).OrderByDescending(m => m.CreatedAt).ToListAsync(cancellationToken);
}

public sealed record MarkContactMessageReadCommand(int Id) : IRequest<bool>;

public sealed class MarkContactMessageReadCommandHandler(IApplicationDbContext context)
    : IRequestHandler<MarkContactMessageReadCommand, bool>
{
    public async Task<bool> Handle(MarkContactMessageReadCommand request, CancellationToken cancellationToken)
    {
        var entity = await context.ContactMessages.FirstOrDefaultAsync(m => m.Id == request.Id && !m.IsDeleted, cancellationToken);
        if (entity is null) return false;
        entity.IsRead = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public sealed record DeleteContactMessageCommand(int Id) : IRequest<bool>;

public sealed class DeleteContactMessageCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteContactMessageCommand, bool>
{
    public async Task<bool> Handle(DeleteContactMessageCommand request, CancellationToken cancellationToken)
    {
        var entity = await context.ContactMessages.FirstOrDefaultAsync(m => m.Id == request.Id && !m.IsDeleted, cancellationToken);
        if (entity is null) return false;
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
