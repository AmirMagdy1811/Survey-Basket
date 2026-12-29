namespace SurveyBasket.Contracts.Questions;

public class AnswerRequestValidator : AbstractValidator<QuestionRequest>
{
    public AnswerRequestValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty()
            .Length(3, 1000);

        RuleFor(x => x.Answers)
            .NotNull();

        RuleFor(x => x.Answers)
            .Must(x => x.Count > 1)
            .WithMessage(" Question should has at least to answers ")
            .When(x => x.Answers != null);

        RuleFor(x => x.Answers)
          .Must(x => x.Distinct().Count() == x.Count())
          .WithMessage("you can Not Add Duplicates Answers for the same Question ")
          .When(x => x.Answers != null);
    }
}