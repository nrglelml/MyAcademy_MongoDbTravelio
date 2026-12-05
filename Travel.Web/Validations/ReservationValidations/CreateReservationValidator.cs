using FluentValidation;
using Microsoft.Extensions.Localization;
using Travel.Web.DTOs.ReservationDtos;

namespace Travel.Web.Validations.ReservationValidations
{
    public class CreateReservationValidator:AbstractValidator<CreateReservation>
    {
        public CreateReservationValidator(IStringLocalizer<SharedResource> L)
        {
            RuleFor(x => x.TourId).NotEmpty().WithMessage(_ => L["Val_TourRequired"]);
            RuleFor(x => x.TourDateId).NotEmpty().WithMessage(_ => L["Val_DateRequired"]);
            RuleFor(x => x.AdultCount).InclusiveBetween(1, 20).WithMessage(_ => L["Val_AdultRange"]);
            RuleFor(x => x.ChildCount).InclusiveBetween(0, 20).WithMessage(_ => L["Val_ChildRange"]);
        }
    }
}
