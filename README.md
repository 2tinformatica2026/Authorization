# Authorization
## A convenient architecture for implementing and configuring authorization infrastructure in Asp.Net Core 8 applicable to both Asp.Net Core 8 MVC and Asp.Net Core 8 Web API patterns.

Require Microsoft.EntityFrameworkCore.SqlServer and Microsoft.EntityFrameworkCore.Tools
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




Follow the instructions to add to the Program.cs file:

using Microsoft.AspNetCore.Http.Features;

using Authorization.UserAuthorization;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

builder.Services.AddControllersWithViews();


//from database

UserAuthorization.AddAuthorizationFromDatabase(builder);

//or

//from json

UserAuthorization.AddAuthorizationFromJson(builder);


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

