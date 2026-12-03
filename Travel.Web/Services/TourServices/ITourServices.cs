using Travel.Web.DTOs.TourDtos;

namespace Travel.Web.Services.TourServices
{
    public interface ITourServices
    {
    
        Task <List<ResultTour>> GetAllAsync(TourFilterDto? filter = null);

        Task <ResultTour?> GetByIdAsync(string id);
        Task CreateAsync(CreateTour dto);
        Task UpdateAsync(UpdateTour dto);
        Task<bool> DeleteAsync(string id);       
        Task ToggleActiveAsync(string id);



    }
}
