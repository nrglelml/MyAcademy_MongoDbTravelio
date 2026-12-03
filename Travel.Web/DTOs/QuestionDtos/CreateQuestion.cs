namespace Travel.Web.DTOs.QuestionDtos
{
    public class CreateQuestion
    {
        public string TourId { get; set; } = string.Empty;
        public string QuestionText { get; set; } = string.Empty;
    }
}
