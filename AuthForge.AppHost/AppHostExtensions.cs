using System;
using System.Collections.Generic;
using System.Text;

namespace AuthForge.AppHost
{
    internal static class AppHostExtensions
    {
        public static IResourceBuilder<IResourceWithConnectionString> AddCustomDatabase(this IDistributedApplicationBuilder builder, string name)
        {
            var useExternalDb = builder.Configuration.GetSection("ConnectionStrings")[name] != null;

            if (useExternalDb)
            {
                // Production/Staging: Switch to external server
                return builder.AddConnectionString(name);
            }

            // Development: Spin up Docker container transparently
            return builder.AddPostgres("postgres")
                          .WithPgAdmin()
                          .AddDatabase(name);
        }

        public static IResourceBuilder<IResourceWithConnectionString> AddCustomCache(this IDistributedApplicationBuilder builder, string name)
        {
            var useExternalCache = builder.Configuration.GetSection("ConnectionStrings")[name] != null;

            if (useExternalCache)
            {
                // Production/Staging: Switch to external server
                return builder.AddConnectionString(name);
            }

            // Development: Spin up Docker container transparently
            return builder.AddRedis(name);
        }
    }
}
