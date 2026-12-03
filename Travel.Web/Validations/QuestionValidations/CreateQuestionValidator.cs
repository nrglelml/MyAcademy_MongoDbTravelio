using FluentValidation;
using Travel.Web.DTOs.QuestionDtos;

namespace Travel.Web.Validations.QuestionValidations
{
    public class CreateQuestionValidator:AbstractValidator<CreateQuestion>
    {
        public CreateQuestionValidator()
        {
            RuleFor(x => x.TourId).NotEmpty();
            RuleFor(x => x.QuestionText)
                .NotEmpty().WithMessage("Lütfen sorunuzu yazın.")
                .MinimumLength(5).WithMessage("Sorunuz en az 5 karakter olmalıdır.")
                .MaximumLength(1000).WithMessage("Sorunuz en fazla 1000 karakter olabilir.");
        }
    }
}
