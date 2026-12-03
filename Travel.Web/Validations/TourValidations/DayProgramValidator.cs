using FluentValidation;
using Travel.Web.DTOs.TourDtos;

namespace Travel.Web.Validations.TourValidations
{
    public class DayProgramValidator:AbstractValidator<DayProgramDto>
    {
        public DayProgramValidator()
        {
            RuleFor(x => x.DayNumber).GreaterThanOrEqualTo(1).WithMessage("Gün numarası en az 1 olmalıdır.");
            RuleFor(x => x.Title).NotEmpty().WithMessage("Gün başlığı zorunludur.").MaximumLength(150);
            RuleFor(x => x.Description).NotEmpty().WithMessage("Gün açıklaması zorunludur.");
            RuleFor(x => x.City).NotEmpty().WithMessage("Şehir zorunludur.").MaximumLength(100);
        }
    }
}
