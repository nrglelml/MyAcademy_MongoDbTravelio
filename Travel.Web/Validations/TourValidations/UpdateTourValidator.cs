using FluentValidation;
using Travel.Web.DTOs.TourDtos;

namespace Travel.Web.Validations.TourValidations
{
    public class UpdateTourValidator:TourRules<UpdateTour>
    {
        public UpdateTourValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
