using FluentValidation;
using Travel.Web.DTOs.ReservationDtos;

namespace Travel.Web.Validations.ReservationValidations
{
    public class CreateReservationValidator:AbstractValidator<CreateReservation>
    {
        public CreateReservationValidator()
        {
            RuleFor(x => x.TourId).NotEmpty().WithMessage("Tur seçilmedi.");
            RuleFor(x => x.TourDateId).NotEmpty().WithMessage("Lütfen bir tur tarihi seçin.");
            RuleFor(x => x.AdultCount).InclusiveBetween(1, 20).WithMessage("En az 1 yetişkin seçmelisiniz.");
            RuleFor(x => x.ChildCount).InclusiveBetween(0, 20).WithMessage("Çocuk sayısı 0 ile 20 arasında olmalıdır.");
        }
    }
}
