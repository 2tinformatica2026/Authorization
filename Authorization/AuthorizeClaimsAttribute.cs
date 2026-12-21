using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Authorization.Configuration;
using System.Security.Claims;

namespace PQPO.UserAuthorization
{
    public class AuthorizeClaimsAttribute : Attribute, IAuthorizationFilter
    {
        public enum ComparisonType
        {
            And,
            Or
        }

        private readonly ComparisonType _comparison;
        private readonly Claim[] _claims;

        public AuthorizeClaims(ComparisonType comparison, params RegisteredClaims.Keys[] keys)
        {
            if (keys == null || keys.Length == 0) throw new ArgumentException("At least one claim is required.");
            _comparison = comparison;
            _claims = keys.Select(RegisteredClaims.KeyToClaim).ToArray();
        }

        private static bool CheckClaims(ClaimsPrincipal user, ComparisonType comparison, IEnumerable<Claim> claims)
        {
            return comparison switch
            {
                ComparisonType.And => claims.All(c => user.HasClaim(c.Type, c.Value)),
                ComparisonType.Or => claims.Any(c => user.HasClaim(c.Type, c.Value)),
                _ => false
            };
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (context.HttpContext.GetEndpoint()?.Metadata.GetMetadata<IAllowAnonymous>() != null)
            {
                return;
            }

            var user = context.HttpContext.User;

            if (user.Identity?.IsAuthenticated != true)
            {
                context.Result = new ChallengeResult();
                return;
            }

            if (!CheckClaims(user, _comparison, _claims))
            {
                context.Result = new ForbidResult();
            }
        }

        public static bool HasClaim(ClaimsPrincipal user, ComparisonType comparison, params (string Type, string Value)[] claims)
        {
            if (claims == null || claims.Length == 0) return false;
            return CheckClaims(user, comparison, claims.Select(c => new Claim(c.Type, c.Value)));
        }

        public static bool HasClaim(ClaimsPrincipal user, ComparisonType comparison, params RegisteredClaims.Keys[] keys)
        {
            if (keys == null || keys.Length == 0) return false;
            return CheckClaims(user, comparison, keys.Select(RegisteredClaims.KeyToClaim));
        }

        public static bool HasClaim(ClaimsPrincipal user, string type, string value)
        {
            return user.HasClaim(type, value);
        }

        public static bool HasClaim(ClaimsPrincipal user, RegisteredClaims.Keys key)
        {
            Claim claim = RegisteredClaims.KeyToClaim(key);
            return user.HasClaim(claim.Type, claim.Value);
        }
    }
}
