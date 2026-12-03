namespace Travel.Web.DTOs.QuestionDtos
{
    public enum QuestionStatus { Pending, Answered, All }
    public class ResultQuestion
    {
        public string Id { get; set; } = string.Empty;
        public string TourId { get; set; } = string.Empty;
        public string TourTitle { get; set; } = string.Empty;     // servis doldurur
        public string UserId { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;
        public string QuestionText { get; set; } = string.Empty;
        public string? AnswerText { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? AnsweredAt { get; set; }
        public bool IsAnswered => !string.IsNullOrWhiteSpace(AnswerText);
    }
}
