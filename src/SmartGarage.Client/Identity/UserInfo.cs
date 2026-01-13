using System.Security.Claims;

namespace SmartGarage.Client.Identity
{
    public record UserInfo(string UserId, string Email, IList<string> Roles, IList<Claim> Claims);
}