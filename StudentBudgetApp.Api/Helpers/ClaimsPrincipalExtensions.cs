using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace StudentBudgetApp.Api.Helpers;

public static class ClaimsPrincipalExtensions
{
    // The user id always comes from the token (Design 3.1)
    public static int GetUserId(this ClaimsPrincipal user)
    {
        return int.Parse(user.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);
    }
}