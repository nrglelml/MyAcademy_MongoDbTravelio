namespace Travel.Web.Models.ViewModels;

public class TourDetailVm
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public string Destination { get; set; } = "";
    public string Country { get; set; } = "";
    public string City { get; set; } = "";
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
    public decimal ChildRate { get; set; }
    public bool IsFavorite { get; set; }
    public List<string> Images { get; set; } = new();
    public List<string> Features { get; set; } = new();
    public List<string> Route { get; set; } = new();
    public List<DayVm> Days { get; set; } = new();
    public List<DateOptVm> Dates { get; set; } = new();
    public double AvgRating { get; set; }
    public int RatingCount { get; set; }
    public int[] StarCounts { get; set; } = new int[6];   // index 1..5
    public List<ReviewVm> Reviews { get; set; } = new();
    public List<QaVm> Questions { get; set; } = new();
    public List<TourCardVm> Similar { get; set; } = new();
}
public record DayVm(int Number, string Title, string Description, string City, string Transport, string Meal);
public record DateOptVm(string Id, string Label, int Remaining, bool SoldOut, bool Low);
public record ReviewVm(string UserName, DateTime CreatedAt, int Rating, string Text);
public record QaVm(string UserName, string Question, string Answer);