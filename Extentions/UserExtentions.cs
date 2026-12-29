using System.Security.Claims;

namespace SurveyBasket.Extentions
{
    public static class UserExtentions
    {
        public static string? GetUserId(this ClaimsPrincipal User) => User.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}
