using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Authorization.Database;

namespace Authorization.UserAuthorization
{
    public class UserAuthorization
    {
        public static void AddAuthorizationFromDatabase(WebApplicationBuilder builder)
        {
            using (var db = new PolicyDb())
            {
                var policy = (from pol in db.policies
                              select new
                              {
                                  PolicyId = pol.PolicyId,
                                  PolicyName = pol.PolicyName,
                              }).ToList();
                foreach (var pol in policy)
                {
                    var claimslist = (from cl in db.claims
                                      join crs in db.crs_policies_claims
                                      on cl.ClaimId equals crs.ClaimId
                                      where crs.PolicyId == pol.PolicyId
                                      select new Claims
                                      {
                                          ClaimType = cl.ClaimType,
                                          ClaimValue = cl.ClaimValue,
                                      }).ToList();

                    builder.Services.AddAuthorization(options =>
                    {
                        options.AddPolicy(pol.PolicyName, policy =>
                        {
                            foreach (var claim in claimslist)
                            {
                                policy.RequireClaim(claim.ClaimType, claim.ClaimValue==null?"": claim.ClaimValue);
                            }
                        });
                    });
                }
            }
        }

        /// <summary>
        /// Load policies and their claims from the json configuration file.
        /// </summary>
        /// <returns>void</returns>
        public static void AddAuthorizationFromJson(WebApplicationBuilder builder)
        {
            // carica le policy e relativi claims dal file di configurazione json
            string? claimtype;
            string? claimvalue;
            var policies = builder.Configuration.GetSection("policy");
            if (policies != null)
            {
                foreach (var pol in policies.GetChildren().ToList())
                {
                    builder.Services.AddAuthorization(options =>
                    {
                        options.AddPolicy(pol.Key, policy =>
                        {
                            foreach (var childchild in pol.GetChildren())
                            {
                                claimtype = childchild.GetSection("ClaimType").Value;
                                claimvalue = childchild.GetSection("ClaimValue").Value;
                                policy.RequireClaim(claimtype==null?"": claimtype, claimvalue == null ? "" : claimvalue);
                            }
                        });
                    });
                }
            }
        }

        public static async Task<bool> HasPolicy(IAuthorizationService Provider,
                                                 ClaimsPrincipal claimsPrincipal,
                                                 string policy)
        {
            try
            {
                var result = await Provider.AuthorizeAsync(claimsPrincipal, policy);
                return result.Succeeded;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }
    }
}
