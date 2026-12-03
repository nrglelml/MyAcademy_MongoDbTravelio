using Travel.Web.DTOs.ReservationDtos;

namespace Travel.Web.Services.ReservationServices
{
    public enum ReservationError { None, UserNotFound, TourNotFound, DateNotFound, DatePassed, NotEnoughQuota }

    public record ReservationResult(bool Success, ReservationError Error, string? ReservationId = null, decimal TotalPrice = 0);

    public interface IReservationService
    {
        Task<ReservationResult> CreateAsync(CreateReservation dto, string userId);
        Task<List<ResultReservation>> GetAllAsync(ReservationFilter? filter = null);
        Task<ResultReservation?> GetByIdAsync(string id);
        Task<List<ResultReservation>> GetByUserAsync(string userId);
        Task<bool> ConfirmAsync(string id);     // Bekliyor -> Onaylandı
        Task<bool> CancelAsync(string id);      // Bekliyor/Onaylandı -> İptal + kontenjan iadesi
        Task<long> CountPendingAsync();
    }
}
