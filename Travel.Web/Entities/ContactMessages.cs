using Travel.Web.Entities.Common;

namespace Travel.Web.Entities
{
    public class ContactMessages:BaseEntity
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Subject { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
