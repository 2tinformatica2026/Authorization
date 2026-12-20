using Microsoft.AspNetCore.Mvc.Filters;

namespace Authorization.UserAuthorization
{
    [AttributeUsage(
        AttributeTargets.Class | AttributeTargets.Method,
        AllowMultiple = false,
        Inherited = true)]
    public sealed class BffIpFilterAttribute : Attribute, IFilterMetadata
    {
        public string[] AllowedIpAddresses { get; }

        public BffIpFilterAttribute(params string[] allowedIpAddresses)
        {
            AllowedIpAddresses = allowedIpAddresses ?? [];
        }
    }
}
