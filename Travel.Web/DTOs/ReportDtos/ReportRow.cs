namespace Travel.Web.DTOs.ReportDtos
{
    public class ReportRow
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string TourTitle { get; set; } = "";
        public DateTime TourDate { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public int Persons => Adults + Children;
        public DateTime ReservationDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "";
        public bool IsCancelled { get; set; }
    }
}
