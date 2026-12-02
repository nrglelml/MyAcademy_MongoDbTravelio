using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Travel.Web.Entities.Common;

namespace Travel.Web.Entities
{
    public class Tour:BaseEntity
    {
        public Dictionary<string, string> Title { get; set; } = new();
        public Dictionary<string, string> Description { get; set; } = new();

        public decimal Price { get; set; }
        public string Country { get; set; }
        public string City { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string CategoryId { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string DestinationId { get; set; }

        public int DurationDays { get; set; }

        public string CoverImageUrl { get; set; }
        public List<string> GalleryImages { get; set; } = new();

        // --- Nested / embedded alanlar ---
        public List<TourDate> TourDates { get; set; } = new();
        public List<DayProgram> DayPrograms { get; set; } = new();
        public List<string> Features { get; set; } = new(); 

        public bool IsActive { get; set; } = true;

        public int ReservationCount { get; set; } = 0;
        public double AverageRating { get; set; } = 0;
        public int RatingCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class TourDate
    {
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();
        public DateTime StartDate { get; set; }
        public int Quota { get; set; }
        public int RemainingQuota { get; set; }
    }

    public class DayProgram
    {
        public int DayNumber { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string City { get; set; }
    }
}
