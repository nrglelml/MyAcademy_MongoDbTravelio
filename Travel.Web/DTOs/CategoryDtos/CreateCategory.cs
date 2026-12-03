namespace Travel.Web.DTOs.CategoryDtos
{
    public class CreateCategory
    {
        public Dictionary<string, string> Name { get; set; } = new();

        public bool IsActive { get; set; } = true;
    }
}
