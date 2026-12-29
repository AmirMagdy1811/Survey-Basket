namespace SurveyBasket.Errors
{
    public record PollErrors
    {
        public static readonly Error PollNotFound =
            new Error("Poll.NotFound ", "No Poll Was Found with the given Id", StatusCodes.Status404NotFound);

        public static readonly Error DuplicatePollTitle =
            new Error("Poll.DuplicatePollTitle ", "Anothe Poll With the same title is already existed ", StatusCodes.Status409Conflict);
    }
}
