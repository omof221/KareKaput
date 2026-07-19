using FluentValidation;

namespace KareKaput.Application.Features.DemoRequests.Commands.CreateDemoRequest;

public sealed class CreateDemoRequestCommandValidator : AbstractValidator<CreateDemoRequestCommand>
{
    public CreateDemoRequestCommandValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().WithMessage("Ad Soyad zorunludur.").MaximumLength(100);
        RuleFor(x => x.ServiceName).NotEmpty().WithMessage("Servis adı zorunludur.").MaximumLength(150);
        RuleFor(x => x.Phone).NotEmpty().WithMessage("Telefon zorunludur.").MaximumLength(20);
        RuleFor(x => x.Email).NotEmpty().WithMessage("E-posta zorunludur.").EmailAddress().WithMessage("Geçerli bir e-posta girin.").MaximumLength(150);
        RuleFor(x => x.Message).MaximumLength(2000);
        RuleFor(x => x.KvkkApproved).Equal(true).WithMessage("KVKK aydınlatma metnini onaylamanız gerekir.");
    }
}
