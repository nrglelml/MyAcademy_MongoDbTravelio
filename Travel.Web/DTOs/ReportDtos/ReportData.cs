namespace Travel.Web.DTOs.ReportDtos
{

    public class ReportData
    {
        public string TourTitle { get; set; } = "";
        public string DateLabel { get; set; } = "";
        public DateTime GeneratedAt { get; set; } = DateTime.Now;
        public bool IncludeCancelled { get; set; }
        public List<ReportRow> Rows { get; set; } = new();
        public int TotalPersons => Rows.Where(r => !r.IsCancelled).Sum(r => r.Persons);
        public decimal TotalRevenue => Rows.Where(r => !r.IsCancelled).Sum(r => r.TotalPrice);
    }
}
