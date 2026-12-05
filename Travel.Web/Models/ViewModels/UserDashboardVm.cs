using Travel.Web.Entities;

namespace Travel.Web.Models.ViewModels
{

    public class UserDashboardVm
    {
        public string UserName { get; set; } = "";
        public int UpcomingCount { get; set; }
        public int CompletedCount { get; set; }
        public int FavoriteCount { get; set; }
        public int ReviewCount { get; set; }
        public NextTripVm? Next { get; set; }
        public List<ActivityVm> Activities { get; set; } = new();
    }
    public class NextTripVm
    {
        public string TourId { get; set; } = "";
        public string TourTitle { get; set; } = "";
        public string Country { get; set; } = "";
        public string? CoverImageUrl { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public int Days { get; set; }
        public int DaysLeft { get; set; }
        public ReservationStatus Status { get; set; }
        public string ReservationNo { get; set; } = "";
    }
    public record ActivityVm(string Kind, string TourTitle, int DaysAgo);   // Kind: Reserved | Reviewed | Asked | Favorited
}
