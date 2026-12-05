using MongoDB.Driver;
using Travel.Web.Entities;
using Travel.Web.Models.ViewModels;
using Travel.Web.Settings;

namespace Travel.Web.Services.CommentServices
{
    public class CommentService : ICommentService
    {
        private readonly IMongoCollection<Comment> _comments;
        private readonly IMongoCollection<Tour> _tours;
        private readonly IMongoCollection<AppUser> _users;

        public CommentService(IMongoDatabase db, IDatabaseSettings s)
        {
            _comments = db.GetCollection<Comment>(s.CommentCollectionName);
            _tours = db.GetCollection<Tour>(s.TourCollectionName);
            _users = db.GetCollection<AppUser>(s.UserCollectionName);
        }

        private static CommentResult Fail(CommentError e) => new(false, e);

        public async Task<CommentResult> CreateAsync(UserCommentVm m)
        {
            var user = await _users.Find(u => u.Id == m.UserId).FirstOrDefaultAsync();
            if (user == null) return Fail(CommentError.UserNotFound);

            if (!await _tours.Find(t => t.Id == m.TourId).AnyAsync()) return Fail(CommentError.TourNotFound);

            // kullanıcı bir tura yalnızca bir yorum yapabilir (düzenleme Yorumlarım'dan)
            if (await _comments.Find(c => c.TourId == m.TourId && c.UserId == m.UserId).AnyAsync())
                return Fail(CommentError.AlreadyReviewed);

            var comment = new Comment
            {
                TourId = m.TourId,
                UserId = m.UserId,
                UserFullName = user.FullName,
                Rating = m.Rating,
                Content = m.Content.Trim(),
                CreatedAt = DateTime.UtcNow
            };
            await _comments.InsertOneAsync(comment);
            return new CommentResult(true, CommentError.None, comment.Id);
        }

        public async Task<List<Comment>> GetAllAsync() =>
            await _comments.Find(_ => true).SortByDescending(c => c.CreatedAt).ToListAsync();

        public async Task<Comment?> GetByIdAsync(string id) =>
            await _comments.Find(c => c.Id == id).FirstOrDefaultAsync();

        public async Task<List<Comment>> GetByUserAsync(string userId) =>
            await _comments.Find(c => c.UserId == userId).SortByDescending(c => c.CreatedAt).ToListAsync();

        public async Task<CommentResult> UpdateAsync(string id, string userId, int rating, string content)
        {
            var comment = await GetByIdAsync(id);
            if (comment == null) return Fail(CommentError.NotFound);
            if (comment.UserId != userId) return Fail(CommentError.Forbidden);

            await _comments.UpdateOneAsync(c => c.Id == id,
                Builders<Comment>.Update.Set(c => c.Rating, rating).Set(c => c.Content, content.Trim()));
            return new CommentResult(true, CommentError.None, id);
        }

        public async Task<CommentResult> DeleteAsync(string id, string userId)
        {
            var comment = await GetByIdAsync(id);
            if (comment == null) return Fail(CommentError.NotFound);
            if (comment.UserId != userId) return Fail(CommentError.Forbidden);

            await _comments.DeleteOneAsync(c => c.Id == id);
            return new CommentResult(true, CommentError.None, id);
        }
    }
}
