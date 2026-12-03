namespace Travel.Web.DTOs.DestinationDtos
{
    public class CreateDestination
    {
        public Dictionary<string, string> Name { get; set; } = new();
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
