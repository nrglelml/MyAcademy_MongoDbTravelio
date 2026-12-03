namespace Travel.Web.DTOs.ReservationDtos
{
    public class CreateReservation
    {
        public string TourId { get; set; } = string.Empty;
        public string TourDateId { get; set; } = string.Empty;
        public int AdultCount { get; set; } = 1;
        public int ChildCount { get; set; }
    }

}
