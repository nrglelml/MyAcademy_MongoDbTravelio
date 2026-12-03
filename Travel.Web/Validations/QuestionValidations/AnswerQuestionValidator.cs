using FluentValidation;
using Travel.Web.DTOs.QuestionDtos;

namespace Travel.Web.Validations.QuestionValidations
{
    public class AnswerQuestionValidator:AbstractValidator<AnswerQuestion>
    {
        public AnswerQuestionValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.AnswerText)
                .NotEmpty().WithMessage("Cevap boş olamaz.")
                .MaximumLength(2000).WithMessage("Cevap en fazla 2000 karakter olabilir.");
        }
    }
}
