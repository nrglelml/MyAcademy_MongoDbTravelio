namespace Travel.Web.DTOs.DestinationDtos
{
    public class UpdateDestination
    {
        public string Id { get; set; }
        public Dictionary<string, string> Name { get; set; } = new();
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
