namespace SurveyBasket.Contracts.Users
{
    public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
    {
        public CreateUserRequestValidator()
        {
            RuleFor(x => x.FirstName)
               .NotEmpty()
               .Length(3, 100);

            RuleFor(x => x.LastName)
                .NotEmpty()
                .Length(3, 100);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
               .NotEmpty()
               .Matches(RegixPattern.Password)
               .WithMessage("Password should be at least 8 digit and should be contains lowercase , NonAlrhnumeric and uppercase");

            RuleFor(x => x.Roles)
           .Must(x => x.Distinct().Count() == x.Count)
           .WithMessage("you can not add dupplicated Role for the same user")
           .When(x => x.Roles != null);

        }
    }
}
