using Travel.Web.DTOs.UserDtos;
using Travel.Web.Entities;

namespace Travel.Web.Services.UserServices
{
    public interface IUserService
    {
        Task<AppUser?> RegisterAsync(RegisterDto dto);
        Task<AppUser?> ValidateLoginAsync(LoginDto dto);
        Task<AppUser?> GetByIdAsync(string id);
    }
}
