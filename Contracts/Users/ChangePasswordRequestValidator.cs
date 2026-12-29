namespace SurveyBasket.Contracts.Users
{
    public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordRequestValidator()
        {


            RuleFor(x => x.CurrentPassword)
                .NotEmpty();



            RuleFor(x => x.NewPassword)
               .NotEmpty()
               .Matches(RegixPattern.Password)
               .WithMessage("Password should be at least 8 digit and should be contains lowercase , NonAlrhnumeric and uppercase")
               .NotEqual(x => x.CurrentPassword)
               .WithMessage("new passw0rd can not be the same as current password");


        }
    }
}
