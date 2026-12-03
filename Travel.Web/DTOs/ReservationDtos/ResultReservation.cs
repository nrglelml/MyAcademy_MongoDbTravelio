using Travel.Web.Entities;

namespace Travel.Web.DTOs.ReservationDtos
{
    public class ResultReservation
    {
        public string Id { get; set; } = string.Empty;
        public string TourId { get; set; } = string.Empty;
        public string TourTitle { get; set; } = string.Empty;
        public string TourDateId { get; set; } = string.Empty;
        public DateTime TourStartDate { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int AdultCount { get; set; }
        public int ChildCount { get; set; }
        public int TotalPersons => AdultCount + ChildCount;
        public decimal TotalPrice { get; set; }
        public ReservationStatus Status { get; set; }
        public DateTime ReservationDate { get; set; }
        public string CustomerFullName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
    }
}
