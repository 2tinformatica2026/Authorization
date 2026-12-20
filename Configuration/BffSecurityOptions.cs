using Authorization.UserAuthorization;
using System.Net;

namespace Authorization.Configuration
{
    public sealed class BffSecurityOptions
    {
        private const string configuration_sectionName = "BffSecurity";
        public List<string> AllowedIpAddresses { get; set; } = [];

        public static void ConfigureServices(WebApplicationBuilder builder)
        {
            // Loading configuration
            builder.Services
                .AddOptions<BffSecurityOptions>()
                .Bind(builder.Configuration.GetSection(configuration_sectionName))
                .Validate(
                    options => options.AllowedIpAddresses.All(
                        address => IPAddress.TryParse(address, out _)),
                    "BffSecurity contains invalid IP addresses.")
                .ValidateOnStart();

            // MVC Filter Registration
            builder.Services.AddControllers(options =>
            {
                options.Filters.AddService<BffIpAuthorizationFilter>();
            });

            builder.Services.AddScoped<BffIpAuthorizationFilter>();
        }
    }
}
