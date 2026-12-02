using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using VOIDLINE.Models.Database;

namespace VOIDLINE.Services;

public class AuthorizationService
{

    public HttpContext _httpContext;

    public AuthorizationService(HttpContext httpContext)
    {
        _httpContext = httpContext;
    }

    public async Task<bool> AuthorizeUser(User user)
    {
        try
        {
            var claims = new List<Claim>
        {
            new Claim(ClaimsIdentity.DefaultNameClaimType, user.Email),
            new Claim(ClaimsIdentity.DefaultRoleClaimType, user.Role!.Name)
        };

            var claimsIdentity = new ClaimsIdentity(claims, "Cookies");
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            await _httpContext.SignInAsync(claimsPrincipal);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
