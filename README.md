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
To make the filter configuration on claims more comfortable, we implemented the <strong>RegisteredClaims</strong> class. 

```csharp

using System.Security.Claims;

namespace Authorization.Configuration
{
    public class RegisteredClaims
    {
        public enum Keys
        {
            Office_Administration,
            Customers_Administrator,
            Suppliers_Administrator,
        }
        public static Claim KeyToClaim(Keys key)
        {
            {
                return key switch
                {
                    Keys.Office_Administration =>
                        new Claim("Office Administration", ""),
                    
                    Keys.DirettoreAmministrativo =>
                        new Claim("Administrator", "Customers"),

                    Keys.ResponsabileDegliAcquisti =>
                        new Claim("Administrator", "Suppliers"),

                    _ => throw new ArgumentOutOfRangeException(nameof(key))
                };
            }
        }
    }
}

```

<img width="200" height="32" alt="IP-Whitelisting" src="https://github.com/user-attachments/assets/204e004d-9c27-40eb-9af0-d5170d3eff8a" />
</br>
The IP White List is an additional authorization mechanism that is particularly useful in BFF (back-end to front-end) calls and should not be confused with CORS (Cross Origin Resource Sharing), which is a browser feature and not a real protection from calls from unauthorized origins.</br>
Overall, three classes participate in its implementation:</br></br>
- <strong>BffSecurityOptions</strong> for loading WhiteList from json configuration file and logging between services;</br></br>
- <strong>BffIpAuthorizationFilter</strong> that checks for the inclusion of the request's IP address with the WhiteList;</br></br>
- <strong>BffIpFilterAttribute</strong> which represents the attribute of the service affected by the verification.</br>

### appsettings.json ###
```json

{

  "BffSecurity": {
    "AllowedIpAddresses": [
      "192.168.1.10",
      "192.168.1.20",
      "10.0.0.15",
      "::1"
    ]
  }

}

```
### Program.cs ###
```csharp
using Microsoft.OpenApi.Models;
using Authorization.UserAuthorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// registration
BffSecurityOptions.ConfigureServices(builder);

//.........

```
### Usage example ###
```csharp

[BffIpFilter()] // Only calls from one of the whitelist's IP addresses will be accepted
public ActionResult ProductsList(int year, int category)
{
 // do something
}

[BffIpFilter("192.168.1.10","10.0.0.15")] // only calls from the two IP addresses indicated and belonging to the whitelist will be accepted
public ActionResult ProductsList(int year, int category)
{
 // do something
}

```
<img width="439" height="34" alt="cors" src="https://github.com/user-attachments/assets/2fe8cf11-23f2-493c-b0d7-288d10cd7390" /></br>

As already mentioned, CORS does not represent an adequate authorization mechanism since its implementation is carried out by the browsers which, among other things, do not block the calls to an origin different than the one that generated the page but at most it prevent the response recovery by JavaScript.</br>
The specification for CORS is included as part of the Fetch Living Standard of the WHATWG. This specification describes how CORS is currently implemented in browsers.</br>
In this project we decided to include a class for configuring CORS to conclude this brief overview on the authorization topic. </br>

### appsettings.json ###
```json

{

  "AllowedOrigins": {
    "Customers": {
      "WithOrigins": [ "https://www.externalHost.com" ],
      "WithMethods": [ "GET", "POST", "PUT" ],
      "WithHeaders": [ "Content-Type", "Authorization" ]
    },
    "Suppliers": {
      "WithOrigins": [
        "https://localhost:7022",
        "https://localhost:7025"
      ],
      "WithMethods": [],
      "WithHeaders": []
    }
  }

}

```

### Program.cs ###
```csharp
using Authorization.Cors;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// registration
Cors.AddPolicy(builder);

//.........

var app = builder.Build();

//......

Cors.UseCors(app);

```

### Usage example ###
```csharp

 [EnableCors("Customers")]
 [HttpGet]
 [Route("Home/Hallo")]
 public ActionResult Hallo()
 {
     return Ok("Hallo");
 }


```


