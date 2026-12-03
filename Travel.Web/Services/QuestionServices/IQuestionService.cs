using Travel.Web.DTOs.QuestionDtos;

namespace Travel.Web.Services.QuestionServices
{
    public interface IQuestionService
    {
        Task<bool> CreateAsync(CreateQuestion dto, string userId);        // kullanıcı tarafı
        Task<List<ResultQuestion>> GetAllAsync(QuestionFilter? filter = null);
        Task<List<ResultQuestion>> GetByTourAsync(string tourId);         // tur detayı
        Task<List<ResultQuestion>> GetByUserAsync(string userId);         // profil: Sorularım
        Task<bool> AnswerAsync(AnswerQuestion dto);                        // admin (ilk cevap veya düzenleme)
        Task<long> CountPendingAsync();
    }
}
