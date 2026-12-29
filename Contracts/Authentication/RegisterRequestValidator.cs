namespace SurveyBasket.Contracts.Authentication;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .Matches(RegixPattern.Password)
            .WithMessage("Password should be at least 8 digit and should be contains lowercase , NonAlrhnumeric and uppercase");

        RuleFor(x => x.FirstName)
           .NotEmpty()
           .Length(3, 100);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .Length(3, 100);

    }
}
