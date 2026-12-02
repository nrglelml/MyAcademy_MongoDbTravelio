using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Travel.Web.Entities.Common;

namespace Travel.Web.Entities
{
    public class Comment:BaseEntity
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string TourId { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; }

        public string UserFullName { get; set; } // denormalize, listeleme sorgusu basitleşsin

        public int Rating { get; set; } // 1-5
        public string Content { get; set; } // kullanıcı üretimi, ÇEVİRİ YOK

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
