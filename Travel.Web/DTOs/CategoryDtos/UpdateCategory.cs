namespace Travel.Web.DTOs.CategoryDtos
{
    public class UpdateCategory
    {
        public string Id { get; set; }
        public Dictionary<string, string> Name { get; set; } = new();
        public bool IsActive { get; set; } = true;
    }
}
