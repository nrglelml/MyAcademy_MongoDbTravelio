using AutoMapper;
using Travel.Web.DTOs.DestinationDtos;
using Travel.Web.Entities;

namespace Travel.Web.Mappings
{
    public class DestinationMappings:Profile
    {
        public DestinationMappings()
        {
            CreateMap<CreateDestination, Destination>();
            CreateMap<UpdateDestination, Destination>();
            CreateMap<Destination, ResultDestination>();
            CreateMap<ResultDestination, UpdateDestination>();
        }
    }
}
