using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace [Application Name].UserAuthorization
{
    public class AuthorizeClaim : Attribute, IAuthorizationFilter
    {
        public string Type { get; private set; }
        public string Value { get; private set; }

        public AuthorizeClaim(string ClaimType, string ClaimValue)
        {
            Type = ClaimType;
            Value = ClaimValue;
        }
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var hasClaim = context.HttpContext.User.Claims.Any(c => c.Type == Type && c.Value == Value);
            if (!hasClaim)
            {
                context.Result = new ForbidResult();
            }
        }
        public static bool HasClaim(ClaimsPrincipal User, string ClaimType, string ClaimValue)
        {
            if (User.Identity != null)
            {
                return User.HasClaim(ClaimType, ClaimValue);
            }
            else return false;
        }
    }

}
