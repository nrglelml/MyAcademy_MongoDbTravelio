using Travel.Web.Entities;

namespace Travel.Web.DTOs.ReservationDtos
{
    public class ReservationFilter
    {
        public string? TourId { get; set; }
        public string? UserId { get; set; }
        public string? Search { get; set; }               // müşteri adı veya e-posta
        public ReservationStatus? Status { get; set; }
        public DateTime? DateFrom { get; set; }           // rezervasyon tarihi aralığı
        public DateTime? DateTo { get; set; }
    }
}
