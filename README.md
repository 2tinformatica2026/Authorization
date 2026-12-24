# Authorization
## A convenient architecture for implementing and configuring authorization infrastructure in Asp.Net Core 8 applicable to both Asp.Net Core 8 MVC and Asp.Net Core 8 Web API patterns.

Require Microsoft.EntityFrameworkCore.SqlServer and Microsoft.EntityFrameworkCore.Tools.</br>
We have added the script for creating and populating the three tables expected from the business logic:
</br>
</br>
<img width="640" height="111" alt="ER" src="https://github.com/user-attachments/assets/cbec3ca4-ad37-47c3-9735-b087bd57ee37" />
</br>
Alternatively, you can load the configuration from the appsettings.json configuration file by adding the following section:

```json

"policy":
 {

    "Office Administration":    
    [    
      {
        "ClaimType": "Office Administration",
        "ClaimValue": ""
      }
    ],
    "Customers Administration": [
      {
        "ClaimType": "Office Administration",
        "ClaimValue": ""
      },      
      {
        "ClaimType": "Administrator",
        "ClaimValue": "Customers"
      }
    ],
    "Suppliers Administration": [
      {
        "ClaimType": "Office Administration",
        "ClaimValue": ""
      },      
      {
        "ClaimType": "Administrator",
        "ClaimValue": "Suppliers"
      },
    ]
}

```
### Program.cs file for Asp.Net Core 8 MVC projects
```csharp
using Microsoft.AspNetCore.Http.Features;
using Authorization.Configuration;
using Authorization.UserAuthorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Application Services Registration

// ip address white list service</br>
BffSecurityOptions.ConfigureServices(builder);

// To register policies and claims from appsettings.json
UserAuthorization.AddAuthorizationFromJson(builder);
// Or
// To register policies and claims from database
UserAuthorization.AddAuthorizationFromDatabase(builder);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```
### Program.cs file for Asp.Net Core 8 Web API

```csharp
using Microsoft.OpenApi.Models;
using Authorization.UserAuthorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo { Title = "MyAPI", Version = "v1" });
    opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme</br>
    {
        In = ParameterLocation.Header,
        Description = "Please enter token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });
    opt.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
});

// To register policies and claims from appsettings.json
UserAuthorization.AddAuthorizationFromJson(builder);
// Or
// To register policies and claims from database
UserAuthorization.AddAuthorizationFromDatabase(builder);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

```

### appsettings.json
</br>

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "policy":
  {

    "Office Administration":    
    [    
      {
        "ClaimType": "Office Administration",
        "ClaimValue": ""
      }
    ],
    "Customers Administration": [
      {
        "ClaimType": "Office Administration",
        "ClaimValue": ""
      },      
      {
        "ClaimType": "Administrator",
        "ClaimValue": "Customers"
      }
    ],
    "Suppliers Administration": [
      {
        "ClaimType": "Office Administration",
        "ClaimValue": ""
      },      
      {
        "ClaimType": "Administrator",
        "ClaimValue": "Suppliers"
      },
    ]
  },
  "BffSecurity": {
    "AllowedIpAddresses": [
    
      "192.168.1.10",
      "192.168.1.20",
      "10.0.0.15",
      "::1"
    ]
  },
  "ConnectionStrings": {
    "PolicyDb": "User ID=***;Password=****;Data Source=******;initial catalog=*****;Encrypt=false;"
  }
}
```
## Folder Authorization - namespace UserAuthorization

### UserAuthorization class

The UserAuthorization class exposes three static methods:</br>
- *public static void AddAuthorizationFromDatabase(WebApplicationBuilder builder)*</br>
- *public static void AddAuthorizationFromJson(WebApplicationBuilder builder)*</br>
- *public static async Task<bool> HasPolicy(IAuthorizationService Provider,ClaimsPrincipal claimsPrincipal,string policy)*
</br>
The first two methods simplify configuring and registering policy service with claims.</br>
The last method checks whether the main claim contains the claims associated with the indicated policy. 

### Attributes classes

We have developed two types of filters. The first to authorize claims the second to authorize IP origin of requests.</br>
#### <ins>AuthorizeClaimAttribute</ins>
It allows you to easily apply authorization characteristics at the level of single or multiple claims to controllers' actions:

```csharp
        [HttpGet]
        [AuthorizeClaims(AuthorizeClaimsAttribute.ComparisonType.Or,
                         RegisteredClaims.Keys.Office_Administration,
                         RegisteredClaims.Keys.Customers_Administrator,
                         RegisteredClaims.Keys.Suppliers_Administrator)]
        public IActionResult Offers()
        {
            return View(new NavigazioneOfferte() { Anno = DateTime.Now.Year });
        }
// or

        [HttpGet]
        [AuthorizeClaims(ComparisonType.Or, 
                         "Office Administration", "",
                         "Administrator", "Customers",
                         "Administrator", "Suppliers")]
        public IActionResult Offers()
        {
            return View(new NavigazioneOfferte() { Anno = DateTime.Now.Year });
        }

// or for uniformity of behaviour

        [HttpGet]
        [AuthorizeClaims("Office Administration", "")]
        public IActionResult Offers()
        {
            return View(new NavigazioneOfferte() { Anno = DateTime.Now.Year });
        }
        
```
To make the filter configuration on claims more comfortable, we implemented the <strong>AuthorizeClaimsAttribute</strong> class. 

```csharp
﻿using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Authorization.Configuration;
using System.Security.Claims;

namespace Authorization.UserAuthorization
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
        public AuthorizeClaimsAttribute(ComparisonType comparison, params RegisteredClaims.Keys[] keys)
        {
            if (keys == null || keys.Length == 0) throw new ArgumentException("At least one claim is required.");
            _comparison = comparison;
            _claims = keys.Select(RegisteredClaims.KeyToClaim).ToArray();
        }
        public AuthorizeClaimsAttribute(ComparisonType comparison, params string[] claims)
        {
            _comparison = comparison;
            if (claims == null || claims.Length == 0 || claims.Length % 2 != 0) throw new ArgumentException("Invalid claims.");
            _claims = Enumerable.Range(0, claims.Length / 2)
                .Select(i => new Claim(claims[i * 2], claims[i * 2 + 1]))
                .ToArray();
        }
        public AuthorizeClaimsAttribute(string type, string value)
        {
            _comparison = ComparisonType.And;
            _claims = [new Claim(type, value)];
        }
        private static bool CheckClaims(ClaimsPrincipal user, ComparisonType comparison, IEnumerable<Claim> claims)
        {
            ArgumentNullException.ThrowIfNull(user);
            ArgumentNullException.ThrowIfNull(claims);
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
```

