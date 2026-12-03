using FluentValidation;
using Travel.Web.DTOs.CategoryDtos;
using Travel.Web.Validations.Common;

namespace Travel.Web.Validations.CategoryValidations
{
    public class CreateCategoryValidator:AbstractValidator<CreateCategory>
    {
        public CreateCategoryValidator()
        {
            RuleFor(x => x.Name)
                .RequiredTurkish("Türkçe kategori adı zorunludur.")
                .MaxLengthEach(100, "Kategori adı en fazla 100 karakter olabilir.");
        }
    }
}
