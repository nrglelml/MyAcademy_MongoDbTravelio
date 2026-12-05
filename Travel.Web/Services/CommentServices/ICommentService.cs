using Travel.Web.Entities;
using Travel.Web.Models.ViewModels;

namespace Travel.Web.Services.CommentServices
{
    public enum CommentError { None, UserNotFound, TourNotFound, AlreadyReviewed, NotFound, Forbidden }
    public record CommentResult(bool Success, CommentError Error, string? CommentId = null);

    public interface ICommentService
    {
        Task<CommentResult> CreateAsync(UserCommentVm model);
        Task<List<Comment>> GetAllAsync();
        Task<Comment?> GetByIdAsync(string id);
        Task<List<Comment>> GetByUserAsync(string userId);
        Task<CommentResult> UpdateAsync(string id, string userId, int rating, string content);
        Task<CommentResult> DeleteAsync(string id, string userId);
    }
}