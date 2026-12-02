using FluentValidation;
using Travel.Web.DTOs.UserDtos;

namespace Travel.Web.Validations.UserValidations
{
    public class RegisterValidator:AbstractValidator<RegisterDto>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("Lütfen adını gir.").MaximumLength(50);
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Lütfen soyadını gir.").MaximumLength(50);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Geçerli bir e-posta adresi gir.");
            RuleFor(x => x.Phone).NotEmpty().WithMessage("Lütfen telefon numaranı gir.").MaximumLength(20);
            RuleFor(x => x.Password)
      .NotEmpty().WithMessage("Şifre gerekli.")
      .MinimumLength(8).WithMessage("Şifren en az 8 karakter olmalı.")
      .Matches(".*[A-Z].*").WithMessage("En az bir büyük harf kullan.")
      .Matches(".*[0-9].*").WithMessage("En az bir rakam kullan.");
            RuleFor(x => x.ConfirmPassword).Equal(x => x.Password).WithMessage("Şifreler eşleşmiyor.");
            RuleFor(x => x.AcceptTerms).Equal(true).WithMessage("Devam etmek için sözleşmeyi kabul etmelisin.");
        }
    }
}
