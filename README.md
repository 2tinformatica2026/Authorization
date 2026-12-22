# Authorization
## A convenient architecture for implementing and configuring authorization infrastructure in Asp.Net Core 8 applicable to both Asp.Net Core 8 MVC and Asp.Net Core 8 Web API patterns.

Require Microsoft.EntityFrameworkCore.SqlServer and Microsoft.EntityFrameworkCore.Tools.</br>
We have added the script for creating and populating the three tables expected from the business logic:
</br>
</br>
<img width="640" height="111" alt="ER" src="https://github.com/user-attachments/assets/cbec3ca4-ad37-47c3-9735-b087bd57ee37" />
</br>
Alternatively, you can load the configuration from the appsettings.json configuration file by adding the following section:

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
</br>

### Program.cs file for Asp.Net Core 8 MVC projects
using Microsoft.AspNetCore.Http.Features;
using Authorization.Configuration;
using Authorization.UserAuthorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.</br>
builder.Services.AddControllersWithViews();</br>
</br>
// Application Services Registration</br>

// ip address white list service</br>
BffSecurityOptions.ConfigureServices(builder);</br>

// To register policies and claims from appsettings.json</br>
UserAuthorization.AddAuthorizationFromJson(builder);</br>
// Or</br>
// To register policies and claims from database</br>
UserAuthorization.AddAuthorizationFromDatabase(builder);</br></br>

var app = builder.Build();</br></br>

// Configure the HTTP request pipeline.</br>
if (!app.Environment.IsDevelopment())</br>
{</br>
    app.UseExceptionHandler("/Home/Error");</br>
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.</br>
    app.UseHsts();</br>
}</br></br>

app.UseHttpsRedirection();</br>
app.UseStaticFiles();</br></br>

app.UseRouting();</br>
app.UseAuthorization();</br></br>

app.MapControllerRoute(</br>
    name: "default",</br>
    pattern: "{controller=Home}/{action=Index}/{id?}");</br></br>

app.Run();</br>

### Program.cs file for Asp.Net Core 8 Web API
</br>
using Microsoft.OpenApi.Models;</br>
using Authorization.UserAuthorization;</br>
</br>
var builder = WebApplication.CreateBuilder(args);</br></br>

// Add services to the container.</br>
builder.Services.AddControllers();</br>
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle</br>
builder.Services.AddEndpointsApiExplorer();</br>
builder.Services.AddSwaggerGen(opt =></br>
{</br>
    opt.SwaggerDoc("v1", new OpenApiInfo { Title = "MyAPI", Version = "v1" });</br>
    opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme</br>
    {</br>
        In = ParameterLocation.Header,</br>
        Description = "Please enter token",</br>
        Name = "Authorization",</br>
        Type = SecuritySchemeType.Http,</br>
        BearerFormat = "JWT",</br>
        Scheme = "bearer"</br>
    });</br>
    opt.AddSecurityRequirement(new OpenApiSecurityRequirement</br>
    {</br>
        {</br>
            new OpenApiSecurityScheme</br>
            {</br>
                Reference = new OpenApiReference</br>
                {</br>
                    Type=ReferenceType.SecurityScheme,</br>
                    Id="Bearer"</br>
                }</br>
            },</br>
            new string[]{}</br>
        }</br>
    });</br>
});</br>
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
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "policy": {
    "Amministratore del sistema": [
    
      {
        "ClaimType": "AmministratoreDelSistema",
        "ClaimValue": 1
      }
    ],
    "Direttore amministrativo": [
      {
        "ClaimType": "DirettoreAmministrativo",
        "ClaimValue": 2
      }
    ],
    "Responsabile degli acquisti": [
      {
        "ClaimType": "ResponsabileDegliAcquisti",
        "ClaimValue": 3
      }
    ],
    "Commerciale": [
      {
        "ClaimType": "Commerciale",
        "ClaimValue": 4
      }
    ],
    "Direttore commerciale": [
      {
        "ClaimType": "DirettoreCommerciale",
        "ClaimValue": 5
      }
    ],
    "Supervisore commesse": [
      {
        "ClaimType": "SupervisoreCommesse",
        "ClaimValue": 6
      }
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







