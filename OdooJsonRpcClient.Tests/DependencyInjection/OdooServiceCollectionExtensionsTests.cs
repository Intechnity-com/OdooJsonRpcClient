using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Shared.Models.Fake;
using OdooJsonRpcClient.Tests.Infrastructure;
using Xunit;

namespace OdooJsonRpcClient.Tests.DependencyInjection
{
    public class OdooServiceCollectionExtensionsTests
    {
        private readonly FakeOdooServer _server = new FakeOdooServer();

        /// <summary>Counts requests sent through the HttpClient from the factory.</summary>
        private sealed class CountingHandler : DelegatingHandler
        {
            public int Count;

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Interlocked.Increment(ref Count);
                return base.SendAsync(request, cancellationToken);
            }
        }

        [Fact]
        public async Task Repository_sends_requests_through_http_client_factory()
        {
            var counter = new CountingHandler();
            var services = new ServiceCollection();
            services.AddOdooClient(_server.CreateConfig())
                .ConfigurePrimaryHttpMessageHandler(() => _server)
                .AddHttpMessageHandler(() => counter);
            using var provider = services.BuildServiceProvider();
            _server.OnObjectCall = r => FakeOdooServer.Result(new[] { new { id = 1, name = "A" } });

            var repository = provider.GetRequiredService<IOdooRepository<TestPartnerOdooModel>>();
            var result = await repository.Query().ToListAsync();

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Should().ContainSingle(x => x.Name == "A");
            counter.Count.Should().Be(2, "login and search_read go through the factory client");
        }

        [Fact]
        public void Client_repositories_and_config_are_registered()
        {
            var config = _server.CreateConfig();
            var services = new ServiceCollection();
            services.AddOdooClient(config);
            using var provider = services.BuildServiceProvider();

            provider.GetRequiredService<OdooClient>().Config.Should().BeSameAs(config);
            provider.GetRequiredService<OdooRepository<TestPartnerOdooModel>>().Config.Should().BeSameAs(config);
            provider.GetRequiredService<IOdooRepository<TestOrderOdooModel>>().Should().BeAssignableTo<OdooRepository<TestOrderOdooModel>>();
        }

        [Fact]
        public void Config_factory_is_called_once_with_service_provider()
        {
            var calls = 0;
            var config = _server.CreateConfig();
            var services = new ServiceCollection();
            services.AddOdooClient(sp => { calls++; return config; });
            using var provider = services.BuildServiceProvider();

            provider.GetRequiredService<OdooClient>();
            provider.GetRequiredService<IOdooRepository<TestPartnerOdooModel>>();

            calls.Should().Be(1);
        }

        [Fact]
        public async Task Client_factory_creates_client_for_user_through_http_client_factory()
        {
            var counter = new CountingHandler();
            var config = _server.CreateConfig();
            config.RetryCount = 3;
            var services = new ServiceCollection();
            services.AddOdooClient(config)
                .ConfigurePrimaryHttpMessageHandler(() => _server)
                .AddHttpMessageHandler(() => counter);
            using var provider = services.BuildServiceProvider();

            var client = provider.GetRequiredService<OdooJsonRpcClient.DependencyInjection.IOdooClientFactory>().Create("factory-user", "secret");
            var login = await client.LoginAsync();

            login.Succeed.Should().BeTrue(login.Message);
            client.Config.UserName.Should().Be("factory-user");
            client.Config.Password.Should().Be("secret");
            client.Config.ApiUrl.Should().Be(config.ApiUrl);
            client.Config.RetryCount.Should().Be(3);
            counter.Count.Should().Be(1);
        }

        [Fact]
        public void Null_arguments_throw()
        {
            var services = new ServiceCollection();

            ((Action)(() => services.AddOdooClient((OdooConfig)null))).Should().Throw<ArgumentNullException>();
            ((Action)(() => services.AddOdooClient((Func<IServiceProvider, OdooConfig>)null))).Should().Throw<ArgumentNullException>();
        }
    }
}
