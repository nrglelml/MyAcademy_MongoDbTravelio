using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Travel.Web.Entities.Common;

namespace Travel.Web.Entities
{
    public enum ReservationStatus
    {
        Pending,   
        Confirmed,  
        Cancelled  
    }

    public class Reservation:BaseEntity
    {


        [BsonRepresentation(BsonType.ObjectId)]
        public string TourId { get; set; }

        public string TourDateId { get; set; } // Tour.TourDates içindeki embedded TourDate.Id

        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; }

        public int AdultCount { get; set; }
        public int ChildCount { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal TotalPrice { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
        public DateTime ReservationDate { get; set; } = DateTime.UtcNow;

        // Rapor için denormalize (Madde 15'teki Excel/PDF alanlarıyla birebir eşleşiyor)
        public string CustomerFullName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }


        public string TourTitle { get; set; } = string.Empty;      // Türkçe tur adı, liste/rapor kolaylığı için kopya
        public DateTime TourStartDate { get; set; }                 // seçilen tur tarihi, kopya

   
    }
}
