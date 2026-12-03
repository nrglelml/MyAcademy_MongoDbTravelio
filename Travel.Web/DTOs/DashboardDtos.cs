using Travel.Web.DTOs.QuestionDtos;
using Travel.Web.DTOs.ReservationDtos;

namespace Travel.Web.DTOs
{
    public class NameCount { public string Name { get; set; } = ""; public int Count { get; set; } }
    public class MonthCount { public string Label { get; set; } = ""; public int Count { get; set; } }

    public class TopTourItem
    {
        public string Title { get; set; } = "";
        public string CoverImageUrl { get; set; } = "";
        public int Reservations { get; set; }
        public int Persons { get; set; }
        public decimal Revenue { get; set; }
    }

    public class TourRatingItem
    {
        public string Title { get; set; } = "";
        public double Average { get; set; }
        public int Count { get; set; }
    }

    public class DashboardData
    {
        public int TotalTours { get; set; }
        public int ActiveTours { get; set; }
        public int PassiveTours { get; set; }
        public int TotalReservations { get; set; }
        public int PendingReservations { get; set; }
        public int TotalUsers { get; set; }
        public int PendingQuestions { get; set; }
        public int ThisMonthReservations { get; set; }
        public int LastMonthReservations { get; set; }

        public List<MonthCount> Monthly { get; set; } = new();
        public List<TopTourItem> TopTours { get; set; } = new();
        public TopTourItem? TopRevenueTour { get; set; }
        public List<NameCount> CategoryTourCounts { get; set; } = new();
        public List<NameCount> DestinationReservations { get; set; } = new();
        public List<TourRatingItem> TourRatings { get; set; } = new();
        public double OverallRating { get; set; }
        public int RatingCount { get; set; }

        public List<ResultReservation> RecentReservations { get; set; } = new();
        public List<ResultQuestion> PendingQuestionList { get; set; } = new();
    }
}
