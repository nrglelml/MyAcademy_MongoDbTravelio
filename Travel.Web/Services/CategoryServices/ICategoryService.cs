using Travel.Web.DTOs.CategoryDtos;

namespace Travel.Web.Services.CategoryServices
{
    public interface ICategoryService
    {
        Task<List<ResultCategory>> GetAllAsync();
        Task<List<ResultCategory>> GetActiveAsync();      // dropdown ve kullanıcı tarafı için
        Task<ResultCategory?> GetByIdAsync(string id);
        Task CreateAsync(CreateCategory dto);
        Task UpdateAsync(UpdateCategory dto);
        Task<bool> DeleteAsync(string id);                // kullanımdaysa false döner
        Task ToggleActiveAsync(string id);
    }
}
