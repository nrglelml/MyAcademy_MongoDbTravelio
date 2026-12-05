using AutoMapper;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;
using Travel.Web.DTOs.QuestionDtos;
using Travel.Web.Entities;
using Travel.Web.Helpers;
using Travel.Web.Settings;

namespace Travel.Web.Services.QuestionServices
{
    public class QuestionService : IQuestionService
    {
        private readonly IMongoCollection<Question> _questions;
        private readonly IMongoCollection<Tour> _tours;
        private readonly IMongoCollection<AppUser> _users;
        private readonly IMapper _mapper;

        public QuestionService(IMongoDatabase db, IDatabaseSettings s, IMapper mapper)
        {
            _questions = db.GetCollection<Question>(s.QuestionCollectionName);
            _tours = db.GetCollection<Tour>(s.TourCollectionName);
            _users = db.GetCollection<AppUser>(s.UserCollectionName);
            _mapper = mapper;
        }
        public async Task<bool> AnswerAsync(AnswerQuestion dto)
        {
            var res = await _questions.UpdateOneAsync(q => q.Id == dto.Id,
               Builders<Question>.Update
                   .Set(q => q.AnswerText, dto.AnswerText.Trim())
                   .Set(q => q.AnsweredAt, DateTime.UtcNow));
            return res.MatchedCount == 1;
        }

        public Task<long> CountPendingAsync()
            => _questions.CountDocumentsAsync(q => q.AnswerText == null || q.AnswerText == "");

        public async Task<bool> CreateAsync(CreateQuestion dto, string userId)
        {
            var user = await _users.Find(u => u.Id == userId).FirstOrDefaultAsync();
            var tourExists = await _tours.Find(t => t.Id == dto.TourId && t.IsActive).AnyAsync();
            if (user == null || !tourExists) return false;

            await _questions.InsertOneAsync(new Question
            {
                TourId = dto.TourId,
                UserId = user.Id,
                UserFullName = user.FullName,
                QuestionText = dto.QuestionText.Trim(),
                CreatedAt = DateTime.UtcNow
            });
            return true;
        }

        public async Task<List<ResultQuestion>> GetAllAsync(QuestionFilter? filter = null)
        {
            filter ??= new QuestionFilter();
            var fb = Builders<Question>.Filter;
            var list = new List<FilterDefinition<Question>>();

            if (filter.Status == QuestionStatus.Pending)
                list.Add(fb.Or(fb.Eq(q => q.AnswerText, null), fb.Eq(q => q.AnswerText, "")));
            else if (filter.Status == QuestionStatus.Answered)
                list.Add(fb.And(fb.Ne(q => q.AnswerText, null), fb.Ne(q => q.AnswerText, "")));

            if (!string.IsNullOrEmpty(filter.TourId)) list.Add(fb.Eq(q => q.TourId, filter.TourId));

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var rx = new BsonRegularExpression(Regex.Escape(filter.Search.Trim()), "i");
                list.Add(fb.Or(fb.Regex(q => q.QuestionText, rx), fb.Regex(q => q.UserFullName, rx)));
            }

            var combined = list.Count > 0 ? fb.And(list) : fb.Empty;

            // Cevapsızlarda en eski soru üstte (önce bekleyen), diğerlerinde en yeni üstte
            var sort = filter.Status == QuestionStatus.Pending
                ? Builders<Question>.Sort.Ascending(q => q.CreatedAt)
                : Builders<Question>.Sort.Descending(q => q.CreatedAt);

            var items = await _questions.Find(combined).Sort(sort).ToListAsync();
            return await ToResultsAsync(items);
        }

        public async Task<List<ResultQuestion>> GetByTourAsync(string tourId)
        {
            var items = await _questions.Find(q => q.TourId == tourId)
                                         .SortByDescending(q => q.CreatedAt).ToListAsync();
            return await ToResultsAsync(items);
        }

        public async Task<List<ResultQuestion>> GetByUserAsync(string userId)
        {
            var items = await _questions.Find(q => q.UserId == userId)
                                        .SortByDescending(q => q.CreatedAt).ToListAsync();
            return await ToResultsAsync(items);
        }


        private async Task<List<ResultQuestion>> ToResultsAsync(List<Question> items)
        {
            var results = _mapper.Map<List<ResultQuestion>>(items);
            var ids = results.Select(r => r.TourId).Distinct().ToList();
            if (ids.Count == 0) return results;

            var titles = (await _tours.Find(Builders<Tour>.Filter.In(t => t.Id, ids))
                                      .Project(t => new { t.Id, t.Title }).ToListAsync())
                         .ToDictionary(t => t.Id, t => t.Title.GetLocalized("tr"));

            foreach (var r in results)
                r.TourTitle = titles.TryGetValue(r.TourId, out var title) ? title : "(silinmiş tur)";
            return results;
        }
        public async Task<Question?> GetByIdAsync(string id) =>
      await _questions.Find(q => q.Id == id).FirstOrDefaultAsync();
        public async Task<QuestionResult> DeleteAsync(string id, string userId)
        {
            var question = await GetByIdAsync(id);
            if (question == null) return Fail(QuestionError.NotFound);
            if (question.UserId != userId) return Fail(QuestionError.Forbidden);
            await _questions.DeleteOneAsync(q => q.Id == id);
            return new QuestionResult(true, QuestionError.None, id);
        }

        private static QuestionResult Fail(QuestionError e) => new(false, e);
    }
}
