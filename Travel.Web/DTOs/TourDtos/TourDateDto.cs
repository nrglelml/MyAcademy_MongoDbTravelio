namespace Travel.Web.DTOs.TourDtos
{
    public class TourDateDto
    {
        public string? Id { get; set; }             
        public DateTime StartDate { get; set; }
        public int Quota { get; set; }
        public int RemainingQuota { get; set; }      // formda sadece gösterilir, admin değiştirmez
    }
}
