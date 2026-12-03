namespace Travel.Web.DTOs.TourDtos
{
    public class ResultTour
    {
        public string Id { get; set; } = string.Empty;
        public Dictionary<string, string> Title { get; set; } = new();
        public Dictionary<string, string> Description { get; set; } = new();

        public decimal Price { get; set; }
        public string Country { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        public string CategoryId { get; set; } = string.Empty;
        public string DestinationId { get; set; } = string.Empty;
        public Dictionary<string, string> CategoryName { get; set; } = new();     // servis doldurur
        public Dictionary<string, string> DestinationName { get; set; } = new();  // servis doldurur

        public int DurationDays { get; set; }
        public string CoverImageUrl { get; set; } = string.Empty;
        public List<string> GalleryImages { get; set; } = new();
        public List<string> Features { get; set; } = new();
        public List<TourDateDto> TourDates { get; set; } = new();
        public List<DayProgramDto> DayPrograms { get; set; } = new();

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
