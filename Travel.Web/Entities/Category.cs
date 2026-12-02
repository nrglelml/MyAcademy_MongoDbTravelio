using Travel.Web.Entities.Common;

namespace Travel.Web.Entities
{
    public class Category:BaseEntity
    {
        public Dictionary<string, string> Name { get; set; } = new(); 

        public bool IsActive { get; set; } = true;
    }
}
