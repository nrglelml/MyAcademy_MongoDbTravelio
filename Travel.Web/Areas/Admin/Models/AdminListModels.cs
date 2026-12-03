namespace Travel.Web.Areas.Admin.Models
{
    public class UserListItem
    {
        public string Id { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Role { get; set; } = "User";
        public DateTime CreatedAt { get; set; }
        public int ReservationCount { get; set; }
    }

    public class CommentListItem
    {
        public string Id { get; set; } = "";
        public string TourId { get; set; } = "";
        public string TourTitle { get; set; } = "";
        public string UserFullName { get; set; } = "";
        public int Rating { get; set; }
        public string Content { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}
