using FluentValidation;
using Microsoft.Extensions.Localization;
using Travel.Web.DTOs.UserDtos;

namespace Travel.Web.Validations.UserValidations
{
    public class RegisterValidator:AbstractValidator<RegisterDto>
    {
        public RegisterValidator(IStringLocalizer<SharedResource> L)
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage(_ => L["Val_FirstNameRequired"])
                .MaximumLength(50).WithMessage(_ => L["Val_NameMax"]);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage(_ => L["Val_LastNameRequired"])
                .MaximumLength(50).WithMessage(_ => L["Val_NameMax"]);

            RuleFor(x => x.Email).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(_ => L["Val_EmailRequired"])
                .EmailAddress().WithMessage(_ => L["Val_EmailInvalid"]);

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage(_ => L["Val_PhoneRequired"])
                .MaximumLength(20).WithMessage(_ => L["Val_PhoneMax"]);

            RuleFor(x => x.Password).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(_ => L["Val_PasswordRequired"])
                .MinimumLength(8).WithMessage(_ => L["Val_PasswordMin"])
                .Matches(".*[A-Z].*").WithMessage(_ => L["Val_PasswordUpper"])
                .Matches(".*[0-9].*").WithMessage(_ => L["Val_PasswordDigit"]);

            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.Password).WithMessage(_ => L["Val_ConfirmMismatch"]);

            RuleFor(x => x.AcceptTerms)
                .Equal(true).WithMessage(_ => L["Val_TermsRequired"]);
        }
    }
}
