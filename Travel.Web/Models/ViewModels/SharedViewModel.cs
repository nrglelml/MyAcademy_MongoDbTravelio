namespace Travel.Web.Models.ViewModels
{
    public record SelectOption(string Id, string Name);

    public class TourCardVm
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string Category { get; set; } = "";
        public string Destination { get; set; } = "";
        public string Country { get; set; } = "";
        public string City { get; set; } = "";
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public string? CoverImageUrl { get; set; }
        public double AvgRating { get; set; }
        public int RatingCount { get; set; }
        public DateTime? NextDate { get; set; }
        public bool SoldOut { get; set; }
    }

    public class DestinationCardVm
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string? ImageUrl { get; set; }
        public int TourCount { get; set; }
        public bool Tall { get; set; }
    }

    public class CommentItemVm
    {
        public string UserName { get; set; } = "";
        public string TourId { get; set; } = "";
        public string TourTitle { get; set; } = "";
        public string Text { get; set; } = "";
        public int Rating { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class HomeVm
    {
        public int TourCount { get; set; }
        public int DestinationCount { get; set; }
        public int UserCount { get; set; }
        public List<SelectOption> Destinations { get; set; } = new();
        public List<SelectOption> Categories { get; set; } = new();
        public List<TourCardVm> PopularTours { get; set; } = new();
        public List<DestinationCardVm> PopularDestinations { get; set; } = new();
        public List<CommentItemVm> LatestComments { get; set; } = new();
    }
    public class AboutVm { 
        public int TourCount { get; set; } 
        public int DestinationCount { get; set; } 
        public int ReviewCount { get; set; } 
    }

}
