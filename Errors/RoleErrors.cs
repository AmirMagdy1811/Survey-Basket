namespace SurveyBasket.Errors
{
    public record class RoleErrors
    {
        public static readonly Error RoleNotFound =
            new Error("Role.RoleNotFound ", "No Role Was Found with the given Id", StatusCodes.Status404NotFound);

        public static readonly Error DuplicateRole =
           new Error("Role.DuplicateRole ", "Another Role With the same Name is already existed ", StatusCodes.Status409Conflict);

        public static readonly Error InvalidPermission =
          new Error("Role.InvalidPermission ", "Invalid Permissions", StatusCodes.Status400BadRequest);
    }
}
