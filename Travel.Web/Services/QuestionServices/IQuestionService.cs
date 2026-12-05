using Travel.Web.DTOs.QuestionDtos;
using Travel.Web.Entities;


namespace Travel.Web.Services.QuestionServices
{
    public enum QuestionError { None, UserNotFound, TourNotFound, NotFound, Forbidden }
    public record QuestionResult(bool Success, QuestionError Error, string? QuestionId = null);
    public interface IQuestionService
    {
        Task<bool> CreateAsync(CreateQuestion dto, string userId);        // kullanıcı tarafı
        Task<List<ResultQuestion>> GetAllAsync(QuestionFilter? filter = null);
        Task<List<ResultQuestion>> GetByTourAsync(string tourId);         // tur detayı
        Task<List<ResultQuestion>> GetByUserAsync(string userId);         // profil: Sorularım
        Task<bool> AnswerAsync(AnswerQuestion dto);                        // admin (ilk cevap veya düzenleme)
        Task<long> CountPendingAsync();
        Task<QuestionResult> DeleteAsync(string id, string userId);
        Task<Question?> GetByIdAsync(string id);
    }
}
