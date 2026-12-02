using Travel.Web.Entities.Common;

namespace Travel.Web.Entities
{
    public class Destination:BaseEntity
    {
        public Dictionary<string, string> Name { get; set; } = new();
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
