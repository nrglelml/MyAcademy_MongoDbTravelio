using FluentValidation;
using Travel.Web.DTOs.TourDtos;

namespace Travel.Web.Validations.TourValidations
{
    public class TourDateValidator:AbstractValidator<TourDateDto>
    {
        public TourDateValidator()
        {
            RuleFor(x => x.StartDate).NotEmpty().WithMessage("Başlangıç tarihi zorunludur.");
            RuleFor(x => x.Quota).GreaterThanOrEqualTo(1).WithMessage("Kontenjan en az 1 olmalıdır.");
        }
    }
}
