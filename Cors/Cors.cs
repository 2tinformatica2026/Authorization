using Microsoft.AspNetCore.Cors.Infrastructure;
//json configurazion example
//  "AllowedOrigins": {
//    "Customers": {
//      "WithOrigins": [ "https://localhost:7020" ],
//      "WithMethods": [ "GET", "POST", "PUT" ],
//      "WithHeaders": [ "Content-Type", "Authorization" ]
//    },
//    "Suppliers": {
//      "WithOrigins": [
//        "https://localhost:7022",
//        "https://localhost:7025"
//      ],
//      "WithMethods": [],
//      "WithHeaders": []
//    }
//  }
namespace Authorization.Cors
{
    public class CORS
    {
        private const string AllowedOriginsConfigRoot = "AllowedOrigins";
        private static string[] NormalizedOrigins(string[] origins)
        {
            for (var i = 0; i < origins.Length; i++) { 
                if (origins[i].EndsWith("/")) origins[i] = origins[i].Substring(0, origins[i].Length - 1);
            }
            return origins;
        }
        public static void AddPolicy(WebApplicationBuilder builder)
        {
            builder.Services.AddCors(options =>
            {
                foreach (var Section in builder.Configuration.GetSection(AllowedOriginsConfigRoot).GetChildren())
                {
                    var WithOrigins = Section.GetSection("WithOrigins").Get<string[]>();
                    var WithMethods = Section.GetSection("WithMethods").Get<string[]>();
                    var WithHeaders = Section.GetSection("WithHeaders").Get<string[]>();
                    options.AddPolicy(Section.Key,
                                      policy =>
                                      {
                                          if (WithOrigins != null) policy.WithOrigins(NormalizedOrigins(WithOrigins));
                                          else policy.AllowAnyOrigin();
                                          if (WithMethods != null) policy.WithMethods(WithMethods);
                                          else policy.AllowAnyMethod();
                                          if (WithHeaders!=null) policy.WithHeaders(WithHeaders);
                                          else policy.AllowAnyHeader();
                                      });
                }
            });
        }
        public static void UseCors(WebApplication app)
        {
            var builder = WebApplication.CreateBuilder();
            foreach (var Section in builder.Configuration.GetSection("AllowedOrigins").GetChildren())
            {
                app.UseCors(Section.Key);
            }
        }
        public static void AddCorsOrigin(HttpContext Context,
                                         ICorsPolicyProvider ICorsPolicyProvider, 
                                         string PolicyName, 
                                         string Origin)
        {
            var policy = ICorsPolicyProvider.GetPolicyAsync(Context, PolicyName);
            var Origins = policy.Result?.Origins;
            if (Origins != null) Origins.Add(Origin);
        }
        public static List<string> Origins(HttpContext Context,
                                           ICorsPolicyProvider ICorsPolicyProvider,
                                           string PolicyName)
        {
            List<string>? policy;
            policy = (List<string>?)ICorsPolicyProvider.GetPolicyAsync(Context, PolicyName).Result?.Origins;
            if (policy == null) policy = new List<string>();
            return policy;
        }
        public static List<string> PolicyNames()
        {
            List<string> result = new List<string>();
            var builder = WebApplication.CreateBuilder();
            foreach (var Section in builder.Configuration.GetSection(AllowedOriginsConfigRoot).GetChildren())
            {
                result.Add(Section.Key);
            }
            return result;
        }
    }
}
