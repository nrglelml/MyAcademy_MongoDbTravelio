namespace Travel.Web.DTOs.TourDtos
{
    public class TourFilterDto
    {
        public string? Search { get; set; }          // tur adı (tüm dillerde arar)
        public string? CategoryId { get; set; }
        public string? DestinationId { get; set; }
        public bool? IsActive { get; set; }

        // ui tarafı filtreleri için (admin listesi kullanmaz)
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }
    }
}
