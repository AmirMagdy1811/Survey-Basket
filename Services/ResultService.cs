namespace SurveyBasket.Services;

public class ResultService(ApplicationDbContext context) : IResultService
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Result<PollVoteResponse>> GetPollVotesAsync(int pollId, CancellationToken cancellationToken = default)
    {
        var pollvotes = await _context.Polls
            .Where(x => x.Id == pollId)
            .Select(x => new PollVoteResponse(
               x.Title,
               x.Votes.Select(v => new VoteResponse(
                $"({v.User.FirstName} {v.User.LastName})",
                  v.SubmittedAt,
                  v.voteAnswers.Select(a => new QuestionAnswerResponse(
                     a.Question.Content,
                     a.Answer.Content
                  ))
               ))

            )).SingleOrDefaultAsync(cancellationToken);
        return pollvotes is null
            ? Result.Failure<PollVoteResponse>(PollErrors.PollNotFound)
            : Result.Success(pollvotes);
    }

    public async Task<Result<IEnumerable<VotesPerDayResponse>>> GetVotePerDaysAsync(int pollId, CancellationToken cancellationToken = default)
    {
        var PollIsExists = await _context.Polls.AnyAsync(x => x.Id == pollId, cancellationToken: cancellationToken);
        if (!PollIsExists)
            return Result.Failure<IEnumerable<VotesPerDayResponse>>(PollErrors.PollNotFound);
        var votesperDay = await _context.Votes
            .Where(x => x.PollId == pollId)
            .GroupBy(x => new { Date = DateOnly.FromDateTime(x.SubmittedAt) })
            .Select(g => new VotesPerDayResponse(
                g.Key.Date,
                g.Count()
                )).ToListAsync(cancellationToken);
        return Result.Success<IEnumerable<VotesPerDayResponse>>(votesperDay);

    }

    public async Task<Result<IEnumerable<VotePerQuestionResponse>>> GetVotePerQuestionAsync(int pollId, CancellationToken cancellationToken = default)
    {
        var PollIsExists = await _context.Polls.AnyAsync(x => x.Id == pollId, cancellationToken: cancellationToken);
        if (!PollIsExists)
            return Result.Failure<IEnumerable<VotePerQuestionResponse>>(PollErrors.PollNotFound);
        var votesPerqQuestion = await _context.VoteAnswers
            .Where(x => x.vote.PollId == pollId)
            .Select(x => new VotePerQuestionResponse(
                x.Question.Content,
                x.Question.Votes
                .GroupBy(x => new { AnswerId = x.AnswerId, AnswerContent = x.Answer.Content })

                .Select(g => new VotePerAnswerResponse(
                    g.Key.AnswerContent,
                    g.Count()
                ))
            )).ToListAsync(cancellationToken);

        return Result.Success<IEnumerable<VotePerQuestionResponse>>(votesPerqQuestion);


    }
}
