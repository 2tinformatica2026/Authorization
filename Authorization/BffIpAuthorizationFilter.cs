using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using Authorization.Configuration;
using System.Net;

namespace Authorization.UserAuthorization
{
    public sealed class BffIpAuthorizationFilter: IAsyncAuthorizationFilter
    {
        private readonly IOptionsMonitor<BffSecurityOptions> _options;

        public BffIpAuthorizationFilter(IOptionsMonitor<BffSecurityOptions> options)
        {
            _options = options;
        }

        public Task OnAuthorizationAsync(
            AuthorizationFilterContext context)
        {
            // Check if the endpoint requires IP control.
            var filters = context.Filters
                .OfType<BffIpFilterAttribute>()
                .ToArray();

            if (filters.Length == 0) return Task.CompletedTask;

            // Recover the global whitelist.
            var configuredIps = _options.CurrentValue.AllowedIpAddresses;

            var allowedIps = configuredIps.Select(ParseIpAddress).ToHashSet();

            // Retrieve the caller's IP address.
            var remoteIp = context.HttpContext.Connection.RemoteIpAddress;

            if (remoteIp is null)
            {
                context.Result = new StatusCodeResult(403);
                return Task.CompletedTask;
            }

            remoteIp = Normalize(remoteIp);

            // Each attribute can only narrow down the global whitelist.
            foreach (var filter in filters)
            {
                if (filter.AllowedIpAddresses.Length == 0)
                    continue;

                var specificIps = filter.AllowedIpAddresses.Select(ParseIpAddress).ToHashSet();

                // A specified IP must necessarily belong to the global whitelist.
                if (!specificIps.IsSubsetOf(allowedIps))
                {
                    throw new InvalidOperationException("BffIpFilter contains IP addresses not present in the global whitelist.");
                }

                allowedIps.IntersectWith(specificIps);
            }

            // final verification.
            if (!allowedIps.Contains(remoteIp))
            {
                context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
            }

            return Task.CompletedTask;
        }

        private static IPAddress ParseIpAddress(string address)
        {
            if (!IPAddress.TryParse(address, out var ip))
            {
                throw new InvalidOperationException($"Invalid IP address: {address}");
            }
            return Normalize(ip);
        }

        private static IPAddress Normalize(IPAddress ip)
        {
            return ip.IsIPv4MappedToIPv6 ? ip.MapToIPv4() : ip;
        }
    }
}
