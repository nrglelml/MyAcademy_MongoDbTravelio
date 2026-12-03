using Travel.Web.DTOs;

namespace Travel.Web.Services.DashboardServices
{
    public interface IDashboardService
    {
        Task<DashboardData> GetAsync();
    }
}
