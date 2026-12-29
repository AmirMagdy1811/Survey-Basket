namespace SurveyBasket.Errors
{
    public record VoteErrors
    {
        public static readonly Error InvalidQuestion =

        new Error("Vote.InvalidQuestion", "Invalid Question ", StatusCodes.Status400BadRequest);

        public static readonly Error DuplicateVote =
             new Error("Vote.DuplicateVote ", "this user already voted Befor for this poll", StatusCodes.Status409Conflict);

    }
}
