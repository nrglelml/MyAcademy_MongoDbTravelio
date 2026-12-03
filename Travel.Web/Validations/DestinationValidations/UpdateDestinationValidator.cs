using FluentValidation;
using Travel.Web.DTOs.DestinationDtos;
using Travel.Web.Validations.Common;

namespace Travel.Web.Validations.DestinationValidations
{
    public class UpdateDestinationValidator:AbstractValidator<UpdateDestination>
    {
        public UpdateDestinationValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name)
             .RequiredTurkish("Türkçe yer adı zorunludur.")
             .MaxLengthEach(100, "Yer adı en fazla 100 karakter olabilir.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("Resim URL'si boş olamaz.")
                .Must(uri => Uri.IsWellFormedUriString(uri, UriKind.Absolute)).WithMessage("Geçerli bir URL giriniz.");
        }
    }
}
