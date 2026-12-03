namespace Travel.Web.DTOs.QuestionDtos
{
    public class QuestionFilter
    {
        public QuestionStatus Status { get; set; } = QuestionStatus.Pending;   // pending=>cevapsız, answered=>cevaplı, all=>tümü
        public string? TourId { get; set; }
        public string? Search { get; set; }
    }
}
