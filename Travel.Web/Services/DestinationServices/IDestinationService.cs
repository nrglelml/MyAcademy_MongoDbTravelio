using Travel.Web.DTOs.DestinationDtos;

namespace Travel.Web.Services.DestinationServices
{
    public interface IDestinationService
    {
        Task<List<ResultDestination>> GetAllAsync();
        Task<List<ResultDestination>> GetActiveAsync();      // dropdown ve kullanıcı tarafı için
        Task<ResultDestination?> GetByIdAsync(string id);
        Task CreateAsync(CreateDestination dto);
        Task UpdateAsync(UpdateDestination dto);
        Task<bool> DeleteAsync(string id);                // kullanımdaysa false döner
        Task ToggleActiveAsync(string id);
    }
}
