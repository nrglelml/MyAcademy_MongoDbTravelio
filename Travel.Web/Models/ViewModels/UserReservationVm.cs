using Travel.Web.Entities;

namespace Travel.Web.Models.ViewModels
{
    public class UserReservationVm
    {
        public string Id { get; set; } = "";
        public string TourId { get; set; } = "";
        public string TourTitle { get; set; } = "";
        public string? CoverImageUrl { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int AdultCount { get; set; }
        public int ChildCount { get; set; }
        public decimal TotalPrice { get; set; }
        public ReservationStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool CanCancel { get; set; }
    }
}
