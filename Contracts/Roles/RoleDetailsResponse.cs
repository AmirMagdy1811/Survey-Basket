namespace SurveyBasket.Contracts.Roles
{
    public record RoleDetailsResponse(string id,
       string Name,
       bool IsDeleted,

       IEnumerable<string> Permissions);


}
