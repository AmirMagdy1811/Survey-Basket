namespace SurveyBasket.Errors
{
    public record UserErrors
    {
        public static readonly Error InvalidCredentials =
            new Error("User.InvalidCredentials", "Invalid email/Password", StatusCodes.Status401Unauthorized);

        public static readonly Error DisabledUser =
           new Error("User.DisabledUser", "Disabled User please contact to your administrator ", StatusCodes.Status401Unauthorized);

        public static readonly Error LockedUser =
           new Error("User.LockedUser", "Locked User please contact to your administrator ", StatusCodes.Status401Unauthorized);

        public static readonly Error UserNotFound =
           new Error("User.UserNotFound ", "No User Was Found with the given Id", StatusCodes.Status404NotFound);

        public static readonly Error InvalidJwtToken =
            new("User.InvalidJwtToken", "Invalid Jwt token", StatusCodes.Status401Unauthorized);

        public static readonly Error InvalidRefreshToken =
            new("User.InvalidRefreshToken", "Invalid refresh token", StatusCodes.Status401Unauthorized);
        public static readonly Error DuplicatedEmail =
           new("User.DuplicatedEmail", "Another user with the same email is already exists ", StatusCodes.Status409Conflict);

        public static readonly Error EmailNotConfirmed =
            new("User.EmailNotConfirmed", " Email is Not Confirmed", StatusCodes.Status401Unauthorized);

        public static readonly Error InvalidCode =
           new("User.InvalidCode", " Invalid Code", StatusCodes.Status401Unauthorized);

        public static readonly Error DuplicatedConfirmation =
          new("User.DuplicatedConfirmation", "this email is already confirmed", StatusCodes.Status400BadRequest);

        public static readonly Error InvalidRole =
         new Error("User.InvalidRole", "Invalid Role", StatusCodes.Status400BadRequest);
    }
}

