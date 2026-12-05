namespace Travel.Web.Models.ViewModels
{
    public class UserQuestionVm
    {
        public string TourId { get; set; } = "";

        public string UserId { get; set; } = "";

        public string QuestionText { get; set; } = "";
    }

    public class UserQuestionListVm
    {
        public string Id { get; set; } = "";
        public string TourId { get; set; } = "";
        public string TourTitle { get; set; } = "";
        public string QuestionText { get; set; } = "";
        public string? AnswerText { get; set; }
        public DateTime CreatedAt { get; set; }

        public bool IsAnswered => !string.IsNullOrWhiteSpace(AnswerText);
    }
}
