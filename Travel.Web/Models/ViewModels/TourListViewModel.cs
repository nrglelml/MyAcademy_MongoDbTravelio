namespace Travel.Web.Models.ViewModels
{
    public record PageHeadVm(string Eyebrow, string Title, string Lead, string Crumb);
    public record FilterOption(string Id, string Name, int Count);

    public class TourListQuery
    {
        public string? Q { get; set; }
        public List<string> Dest { get; set; } = new();
        public List<string> Cat { get; set; } = new();
        public List<string> Dur { get; set; } = new();
        public List<string> Price { get; set; } = new();
        public string? Rating { get; set; }
        public DateTime? StartDate { get; set; }
        public string? Sort { get; set; }
        public int Page { get; set; } = 1;

        // Ana sayfa arama kutusu ve destinasyon linkleri için (tek seçim)
        public string? DestinationId { get; set; }
        public string? CategoryId { get; set; }
    }

    public class TourListVm
    {
        public List<TourCardVm> Tours { get; set; } = new();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
        public TourListQuery Query { get; set; } = new();
        public List<FilterOption> Destinations { get; set; } = new();
        public List<FilterOption> Categories { get; set; } = new();
    }

    public static class TourFilterOptions
    {
        public record RangeOpt(string Key, string LabelKey, int Min, int Max);
        public record RatingOpt(string Key, string LabelKey, double Min, int Stars);

        public static readonly RangeOpt[] Durations =
        {
            new("d1", "Tours_Dur1", 1, 3),
            new("d2", "Tours_Dur2", 4, 5),
            new("d3", "Tours_Dur3", 6, 7),
            new("d4", "Tours_Dur4", 8, 999)
        };

        public static readonly RangeOpt[] Prices =
        {
            new("p1", "Tours_Price1", 0, 25000),
            new("p2", "Tours_Price2", 25000, 40000),
            new("p3", "Tours_Price3", 40000, 60000),
            new("p4", "Tours_Price4", 60000, int.MaxValue)
        };

        public static readonly RatingOpt[] Ratings =
        {
            new("r45", "Tours_Rating45", 4.5, 5),
            new("r40", "Tours_Rating40", 4.0, 4),
            new("r35", "Tours_Rating35", 3.5, 3)
        };
    }
}
