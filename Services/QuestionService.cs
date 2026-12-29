

using Microsoft.Extensions.Caching.Hybrid;
using System.Linq.Dynamic.Core;

namespace SurveyBasket.Services;

public class QuestionService(ApplicationDbContext context, HybridCache hybridCache, ILogger<QuestionService> logger) : IQuestionService
{
    private readonly ApplicationDbContext _context = context;
    private readonly HybridCache _hybridCache = hybridCache;

    private readonly ILogger<QuestionService> _logger = logger;
    private const string _cachePrifix = "avialableQuestions";

    public async Task<Result<PaginatedList<QuestionResponse>>> GetAllAsync(int Pollid, RequestFilters filters, CancellationToken cancellationToken = default)
    {
        var PollIsExists = await _context.Polls.AnyAsync(x => x.Id == Pollid, cancellationToken: cancellationToken);
        if (!PollIsExists)
            return Result.Failure<PaginatedList<QuestionResponse>>(PollErrors.PollNotFound);

        var cachekey = $"{_cachePrifix}-{Pollid}";

        var query = _context.Questions
            .Where(x => x.PollId == Pollid);
        if (!string.IsNullOrEmpty(filters.SearchValue))
        {
            query = query.Where(x => x.Content.Contains(filters.SearchValue));
        }

        if (!string.IsNullOrEmpty(filters.SortCoulmn))
        {
            query = query.OrderBy($"{filters.SortCoulmn} {filters.SortDirection}");
        }
        var source = query
                       .Include(x => x.Answers)
                      //.Select(q=> new QuestionResponse(
                      //    q.Id
                      //    , q.Content
                      //    , q.Answers.Select(a=> new AnswerResponse(a.Id , a.Content)))
                      .ProjectToType<QuestionResponse>()
                      .AsNoTracking();


        var questions = await PaginatedList<QuestionResponse>.CreateAsync(source, filters.PageNumber, filters.PageSize, cancellationToken);

        return Result.Success(questions);


    }

    public async Task<Result<IEnumerable<QuestionResponse>>> GetAvailableAsync(int Pollid, string userId, CancellationToken cancellationToken = default)
    {
        var hasVote = await _context.Votes.AnyAsync(x => x.PollId == Pollid && x.UserId == userId, cancellationToken);
        if (hasVote)
            return Result.Failure<IEnumerable<QuestionResponse>>(VoteErrors.DuplicateVote);

        var pollIsExists = await _context.Polls.AnyAsync(x => x.Id == Pollid && x.IsPublished && x.StartsAt <= DateOnly.FromDateTime(DateTime.UtcNow) && x.EndsAt >= DateOnly.FromDateTime(DateTime.UtcNow));
        if (!pollIsExists)
            return Result.Failure<IEnumerable<QuestionResponse>>(PollErrors.PollNotFound);

        var cachekey = $"{_cachePrifix}-{Pollid}";

        // Distributed cache
        //var cahedQuestions = await _cacheService.GetAsync<IEnumerable<QuestionResponse>>(cachekey, cancellationToken);
        //IEnumerable<QuestionResponse> questions = [];
        //if(cahedQuestions is null)
        //{
        //    _logger.LogInformation("select Questions from DataBase");
        //    questions = await _context.Questions
        //           .Where(x => x.PollId == Pollid && x.IsActive)
        //           .Include(x => x.Answers)
        //           .Select(q => new QuestionResponse(
        //                 q.Id,
        //                 q.Content,
        //                 q.Answers.Where(a => a.IsActive).Select(a => new Contracts.Answers.AnswerResponse(a.Id, a.Content))
        //                                 ))
        //           .AsNoTracking()
        //           .ToListAsync(cancellationToken);
        //    await _cacheService.SetAsync(cachekey, questions, cancellationToken);
        //}
        //else
        //{
        //    _logger.LogInformation("Get Questions from Cache");

        //    questions = cahedQuestions;
        //}
        var questions = await _hybridCache.GetOrCreateAsync<IEnumerable<QuestionResponse>>(
            cachekey,
           async cachEntry => await _context.Questions
               .Where(x => x.PollId == Pollid && x.IsActive)
               .Include(x => x.Answers)
               .Select(q => new QuestionResponse(
                       q.Id,
                       q.Content,
                       q.Answers.Where(a => a.IsActive).Select(a => new Contracts.Answers.AnswerResponse(a.Id, a.Content))
                                         ))
                .AsNoTracking()
                .ToListAsync(cancellationToken)

            );

        return Result.Success(questions!);

    }

    public async Task<Result<QuestionResponse>> GetAsync(int Pollid, int id, CancellationToken cancellationToken = default)
    {
        var question = await _context.Questions
            .Where(x => x.PollId == Pollid && x.Id == id)
            .Include(x => x.Answers)

            .ProjectToType<QuestionResponse>()
            .AsNoTracking()
            .SingleOrDefaultAsync(cancellationToken);

        if (question is null)
            return Result.Failure<QuestionResponse>(QuestionErrors.QuestionNotFound);
        return Result.Success(question);
    }

    public async Task<Result<QuestionResponse>> AddAsync(int Pollid, QuestionRequest request, CancellationToken cancellationToken = default)
    {
        var PollIsExists = await _context.Polls.AnyAsync(x => x.Id == Pollid, cancellationToken: cancellationToken);
        if (!PollIsExists)
            return Result.Failure<QuestionResponse>(PollErrors.PollNotFound);

        var questionIsExists = await _context.Questions.AnyAsync(x => x.Content == request.Content && x.PollId == Pollid, cancellationToken: cancellationToken);
        if (questionIsExists)
            return Result.Failure<QuestionResponse>(QuestionErrors.DuplicateQuestionContent);
        var question = request.Adapt<Question>();
        question.PollId = Pollid;

        // request.Answers.ForEach(answer => question.Answers.Add(new Answer { Content = answer }));

        await _context.AddAsync(question, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        await _hybridCache.RemoveAsync($"{_cachePrifix}-{Pollid}", cancellationToken);

        return Result.Success(question.Adapt<QuestionResponse>());

    }

    public async Task<Result> UpdateAsync(int Pollid, int id, QuestionRequest request, CancellationToken cancellationToken = default)
    {
        var questionIsExists = await _context.Questions
                                   .AnyAsync(x => x.PollId == Pollid
                                   && x.Id != id
                                   && x.Content == request.Content,
                                   cancellationToken);
        if (questionIsExists)
            return Result.Failure(QuestionErrors.DuplicateQuestionContent);

        var question = await _context.Questions
                 .Include(x => x.Answers)
                 .SingleOrDefaultAsync(x => x.PollId == Pollid && x.Id == id);

        if (question is null)
            return Result.Failure(QuestionErrors.QuestionNotFound);

        question.Content = request.Content;

        // current Answer 
        var currentAnswers = question.Answers.Select(x => x.Content).ToList();

        // add new Answers 

        var newAnswers = request.Answers.Except(currentAnswers).ToList();

        newAnswers.ForEach(answer =>
        {
            question.Answers.Add(new Answer { Content = answer });
        });

        question.Answers.ToList().ForEach(answer =>
        {
            answer.IsActive = request.Answers.Contains(answer.Content);
        });

        await _context.SaveChangesAsync(cancellationToken);
        await _hybridCache.RemoveAsync($"{_cachePrifix}-{Pollid}", cancellationToken);

        return Result.Success();

    }

    public async Task<Result> ToggleStatusAsync(int pollid, int id, CancellationToken cancellationToken = default)
    {
        var question = await _context.Questions.SingleOrDefaultAsync(x => x.PollId == pollid && x.Id == id);

        if (question is null)
            return Result.Failure(QuestionErrors.QuestionNotFound);

        question.IsActive = !question.IsActive;

        await _context.SaveChangesAsync(cancellationToken);
        await _hybridCache.RemoveAsync($"{_cachePrifix}-{pollid}", cancellationToken);

        return Result.Success();
    }


}