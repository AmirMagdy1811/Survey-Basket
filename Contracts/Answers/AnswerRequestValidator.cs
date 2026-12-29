namespace SurveyBasket.Contracts.Answers;

//public class AnswerRequestValidator : AbstractValidator<AnswerRequest>
//{
//public AnswerRequestValidator()
//{
//    RuleFor(x => x.Content)
//        .NotEmpty()
//        .Length(3, 1000);
//    RuleFor(x => x.Answers)
//        .Must(x => x.Count > 1)
//        .WithMessage(" Question should has at least to answers ");

//    RuleFor(x => x.Answers)
//      .Must(x => x.Distinct().Count() == x.Count())
//      .WithMessage("you can Not Add Duplicates Answers for the same Question ");
//}
