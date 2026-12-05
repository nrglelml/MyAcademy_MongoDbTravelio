namespace Travel.Web.Models.ViewModels;

public class UserCommentListVm
{
    public string Id { get; set; } = "";
    public string TourId { get; set; } = "";
    public string TourTitle { get; set; } = "";
    public int Rating { get; set; }
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}