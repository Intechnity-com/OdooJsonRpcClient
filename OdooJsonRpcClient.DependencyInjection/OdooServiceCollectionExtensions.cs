using System;
using System.Threading;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OdooJsonRpcClient.DependencyInjection;
using OdooJsonRpcClient;
using OdooJsonRpcClient.Models;

// same namespace as AddHttpClient / AddLogging, so AddOdooClient is found without extra using
namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>
    /// Registers <see cref="OdooClient"/>, <see cref="IOdooClientFactory"/>, <see cref="IOdooRepository{T}"/> and <see cref="OdooRepository{T}"/> with HttpClient from IHttpClientFactory.
    /// </summary>
    public static class OdooServiceCollectionExtensions
    {
        /// <summary>
        /// Registers Odoo client and repositories of every model for <paramref name="config"/>, e.g.
        /// <c>services.AddOdooClient(new OdooConfig(url, db, user, password))</c>, then inject
        /// <c>IOdooRepository&lt;ProductOdooModel&gt;</c> or <c>OdooClient</c>.
        /// </summary>
        /// <param name="services">Service collection.</param>
        /// <param name="config">Connection settings.</param>
        /// <returns>Builder of the HttpClient used by the client, e.g. to add a handler or a proxy.</returns>
        public static IHttpClientBuilder AddOdooClient(this IServiceCollection services, OdooConfig config)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));
            return services.AddOdooClient(_ => config);
        }

        /// <summary>
        /// Registers Odoo client and repositories of every model with connection settings created from other services, e.g. from options:
        /// <c>services.AddOdooClient(sp =&gt; sp.GetRequiredService&lt;IOptions&lt;MyOdooOptions&gt;&gt;().Value.ToOdooConfig())</c>.
        /// </summary>
        /// <param name="services">Service collection.</param>
        /// <param name="configFactory">Creates connection settings, called once.</param>
        /// <returns>Builder of the HttpClient used by the client, e.g. to add a handler or a proxy.</returns>
        public static IHttpClientBuilder AddOdooClient(this IServiceCollection services, Func<IServiceProvider, OdooConfig> configFactory)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            if (configFactory == null) throw new ArgumentNullException(nameof(configFactory));

            services.TryAddSingleton(configFactory);
            services.TryAddTransient(typeof(IOdooRepository<>), typeof(OdooClientRepository<>));
            services.TryAddTransient(typeof(OdooRepository<>), typeof(OdooClientRepository<>));

            var builder = services
                .AddHttpClient<OdooClient, OdooClient>((httpClient, serviceProvider) => new OdooClient(serviceProvider.GetRequiredService<OdooConfig>(), httpClient))
                // timeouts are handled per request (OdooConfig.Timeout)
                .ConfigureHttpClient(httpClient => httpClient.Timeout = Timeout.InfiniteTimeSpan)
                .ConfigurePrimaryHttpMessageHandler(() => OdooClient.CreateHttpMessageHandler());

            services.TryAddSingleton<IOdooClientFactory>(serviceProvider => new OdooClientFactory(
                serviceProvider.GetRequiredService<System.Net.Http.IHttpClientFactory>(), serviceProvider.GetRequiredService<OdooConfig>(), builder.Name));

            return builder;
        }
    }
}
