namespace SurveyBasket.Errors
{
    public record QuestionErrors
    {
        public static readonly Error QuestionNotFound =
            new Error("Question.NotFound ", "No Question Was Found with the given Id", StatusCodes.Status404NotFound);

        public static readonly Error DuplicateQuestionContent =
            new Error("Question.DuplicateQuestionContent", "Another question With the same Content is already existed ", StatusCodes.Status409Conflict);
    }
}
