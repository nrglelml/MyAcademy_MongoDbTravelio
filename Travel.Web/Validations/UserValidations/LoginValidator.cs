using FluentValidation;
using Microsoft.Extensions.Localization;
using Travel.Web.DTOs.UserDtos;

namespace Travel.Web.Validations.UserValidations
{
    public class LoginValidator:AbstractValidator<LoginDto>
    {
        public LoginValidator(IStringLocalizer<SharedResource> L)
        {
            RuleFor(x => x.Email).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(_ => L["Val_EmailRequired"])
                .EmailAddress().WithMessage(_ => L["Val_EmailInvalid"]);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(_ => L["Val_PasswordRequired"]);
        }
    }
}
