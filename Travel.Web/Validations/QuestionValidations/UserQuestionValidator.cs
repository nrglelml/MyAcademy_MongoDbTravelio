using FluentValidation;
using Microsoft.Extensions.Localization;
using Travel.Web.Models.ViewModels;

namespace Travel.Web.Validations.QuestionValidations
{

    public class UserQuestionValidator : AbstractValidator<UserQuestionVm>
    {
        public UserQuestionValidator(IStringLocalizer<SharedResource> L)
        {
            RuleFor(x => x.TourId).NotEmpty().WithMessage(_ => L["Val_TourRequired"]);
            RuleFor(x => x.UserId).NotEmpty().WithMessage(_ => L["Val_UserRequired"]);
            RuleFor(x => x.QuestionText)
                .NotEmpty().WithMessage(_ => L["Val_QuestionRequired"])
                .MaximumLength(500).WithMessage(_ => L["Val_QuestionMax"]);
        }
    }
}
