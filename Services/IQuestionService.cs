namespace SurveyBasket.Services;

public interface IQuestionService
{
    Task<Result<PaginatedList<QuestionResponse>>> GetAllAsync(int Pollid, RequestFilters filters, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<QuestionResponse>>> GetAvailableAsync(int Pollid, string userId, CancellationToken cancellationToken = default);
    Task<Result<QuestionResponse>> GetAsync(int Pollid, int id, CancellationToken cancellationToken = default);
    Task<Result<QuestionResponse>> AddAsync(int Pollid, QuestionRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(int Pollid, int id, QuestionRequest request, CancellationToken cancellationToken = default);
    Task<Result> ToggleStatusAsync(int pollid, int id, CancellationToken cancellationToken = default);

}