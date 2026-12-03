using AutoMapper;
using Travel.Web.DTOs.QuestionDtos;
using Travel.Web.Entities;

namespace Travel.Web.Mappings
{
    public class QuestionMappings:Profile
    {
        public QuestionMappings()
        {

            CreateMap<Question, ResultQuestion>()
                .ForMember(d => d.TourTitle, o => o.Ignore());
        }
    }
}
