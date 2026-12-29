namespace SurveyBasket.Contracts.Authentication;

public class RestPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
{
    public RestPasswordRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();
        RuleFor(x => x.Code)
           .NotEmpty();


        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .Matches(RegixPattern.Password)
            .WithMessage("Password should be at least 8 digit and should be contains lowercase , NonAlrhnumeric and uppercase");


    }
}
