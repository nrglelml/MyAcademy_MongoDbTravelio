using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Travel.Web.Entities.Common;

namespace Travel.Web.Entities
{
    public class Question:BaseEntity
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string TourId { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; }

        public string UserFullName { get; set; }

        public string QuestionText { get; set; }
        public string? AnswerText { get; set; } // null = cevaplanmamış
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? AnsweredAt { get; set; }
    }
}
