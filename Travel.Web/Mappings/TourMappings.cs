using AutoMapper;
using MongoDB.Bson;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Entities;

namespace Travel.Web.Mappings
{
    public class TourMappings:Profile
    {
        public TourMappings()
        {
            CreateMap<TourDateDto, TourDate>()
              .ForMember(d => d.Id, o => o.MapFrom(s =>
                  string.IsNullOrEmpty(s.Id) ? ObjectId.GenerateNewId().ToString() : s.Id))
              .ForMember(d => d.RemainingQuota, o => o.Ignore());   // kontenjan mantığını servis yönetir
            CreateMap<TourDate, TourDateDto>();

            CreateMap<DayProgramDto, DayProgram>().ReverseMap();

            CreateMap<CreateTour, Tour>();
            CreateMap<UpdateTour, Tour>();

            CreateMap<Tour, ResultTour>()
                .ForMember(d => d.CategoryName, o => o.Ignore())
                .ForMember(d => d.DestinationName, o => o.Ignore());

            CreateMap<ResultTour, UpdateTour>();   // düzenleme formunu doldurmak için
        }
    }
}
