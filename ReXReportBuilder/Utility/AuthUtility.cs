using System.Security.Claims;

namespace ReXReportBuilder.Controllers
{
    public class AuthUtility
    {
        public static string? GetUserIdFromIdentity(ClaimsPrincipal user)
        {
            if (user != null && user.Identity != null && user.Identity.IsAuthenticated)
            {
                return user.FindFirst("user_id")?.Value; // Replace "user_id" with the actual claim type
            }
            return null;
        }
    }
}