using FluentValidation;
using Microsoft.Extensions.Localization;
using Travel.Web.Models.ViewModels;

namespace Travel.Web.Validations.ReservationValidations
{
    public class CreateCommentValidator : AbstractValidator<UserCommentVm>
    {
        public CreateCommentValidator(IStringLocalizer<SharedResource> L)
        {
            RuleFor(x => x.TourId).NotEmpty().WithMessage(_ => L["Val_TourRequired"]);
            RuleFor(x => x.UserId).NotEmpty().WithMessage(_ => L["Val_UserRequired"]);
            RuleFor(x => x.Rating)
                .Must(r => r != 0).WithMessage(_ => L["Val_RatingRequired"])
                .InclusiveBetween(1, 5).WithMessage(_ => L["Val_RatingRange"]);
            RuleFor(x => x.Content)
                .NotEmpty().WithMessage(_ => L["Val_ContentRequired"])
                .MaximumLength(500).WithMessage(_ => L["Val_ContentMax"]);
        }
    }
}