using FluentValidation;

namespace KareKaput.Application.Features.DemoRequests.Commands.ReplyDemoRequest;

public sealed class ReplyDemoRequestCommandValidator : AbstractValidator<ReplyDemoRequestCommand>
{
    public ReplyDemoRequestCommandValidator()
    {
        RuleFor(x => x.DemoRequestId).GreaterThan(0);
        RuleFor(x => x.Subject).NotEmpty().WithMessage("Konu zorunludur.").MaximumLength(200);
        RuleFor(x => x.Body).NotEmpty().WithMessage("Mesaj içeriği zorunludur.");
        RuleFor(x => x.SentByUserName).NotEmpty();
    }
}
