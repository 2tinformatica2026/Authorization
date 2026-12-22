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
</br>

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
}</br></br>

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
    });</br>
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
```
</br>
builder.Configuration.AddJsonFile("system.json", optional: false, reloadOnChange: true);</br>
// To register policies and claims from appsettings.json</br>
UserAuthorization.AddAuthorizationFromJson(builder);</br>
// Or</br>
// To register policies and claims from database</br>
UserAuthorization.AddAuthorizationFromDatabase(builder);</br></br>
</br>
var app = builder.Build();</br>
</br>
// Configure the HTTP request pipeline.</br>
if (app.Environment.IsDevelopment())</br>
{</br>
    app.UseSwagger();</br>
    app.UseSwaggerUI();</br>
}</br>
</br>
app.UseHttpsRedirection();</br>
</br>
app.UseAuthorization();</br>
</br>
app.MapControllers();</br>
</br>
app.Run();

</br>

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
