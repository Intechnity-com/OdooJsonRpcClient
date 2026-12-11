using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using FluentAssertions;
using PortaCapena.OdooJsonRpcClient.Models;
using PortaCapena.OdooJsonRpcClient.Shared.Models.Fake;
using PortaCapena.OdooJsonRpcClient.Tests.Infrastructure;
using Xunit;

namespace PortaCapena.OdooJsonRpcClient.Tests.Client
{
    public class OdooRequestRetryTests
    {
        private readonly FakeOdooServer _server = new FakeOdooServer();

        private static HttpRequestException ConnectionAborted() => new HttpRequestException("connection aborted", new IOException("aborted"));

        /// <summary>First <paramref name="failures"/> object calls break the connection, the next ones answer.</summary>
        private OdooClient CreateClient(int failures, Action<OdooConfig> configure = null)
        {
            var calls = 0;
            _server.OnObjectCall = r => ++calls <= failures ? throw ConnectionAborted() : FakeOdooServer.Result(r.ModelMethod == "create" ? (object)42 : new object[0]);
            var config = _server.CreateConfig();
            configure?.Invoke(config);
            return new OdooClient(config, new HttpClient(_server));
        }

        [Fact]
        public async Task Read_is_repeated_once_by_default_after_connection_error()
        {
            var client = CreateClient(failures: 1);

            var result = await client.GetAsync<TestPartnerOdooModel>();

            result.Succeed.Should().BeTrue(result.Message);
            _server.ObjectCalls.Should().HaveCount(2).And.OnlyContain(x => x.ModelMethod == "search_read");
        }

        [Fact]
        public async Task Read_is_repeated_as_many_times_as_configured()
        {
            var client = CreateClient(failures: 2, x => x.RetryCount = 2);

            var result = await client.GetAsync<TestPartnerOdooModel>();

            result.Succeed.Should().BeTrue(result.Message);
            _server.ObjectCalls.Should().HaveCount(3);
        }

        [Fact]
        public async Task Read_fails_when_connection_breaks_more_times_than_retries()
        {
            var client = CreateClient(failures: 2);

            var result = await client.GetAsync<TestPartnerOdooModel>();

            result.Failed.Should().BeTrue();
            result.Message.Should().Contain("connection aborted");
            _server.ObjectCalls.Should().HaveCount(2);
        }

        [Fact]
        public async Task Zero_retry_count_turns_retries_off()
        {
            var client = CreateClient(failures: 1, x => x.RetryCount = 0);

            var result = await client.GetAsync<TestPartnerOdooModel>();

            result.Failed.Should().BeTrue();
            _server.ObjectCalls.Should().ContainSingle();
        }

        [Fact]
        public async Task Broken_action_returns_failed_result_without_retry()
        {
            var client = CreateClient(failures: 1);

            var result = await client.ActionAsync<object>("res.partner", "action_archive", 1);

            result.Failed.Should().BeTrue();
            _server.ObjectCalls.Should().ContainSingle();
        }

        [Fact]
        public async Task Broken_write_returns_failed_result_without_retry()
        {
            var client = CreateClient(failures: 1);

            var result = await client.CreateAsync(new TestPartnerCreateModel { Name = "A" });

            result.Failed.Should().BeTrue();
            _server.ObjectCalls.Should().ContainSingle();
        }

        [Fact]
        public async Task Read_is_repeated_with_json_api()
        {
            var server = new FakeOdooJsonApiServer();
            var calls = 0;
            server.OnModelCall = r => ++calls == 1 ? throw ConnectionAborted() : FakeOdooJsonApiServer.Value(new object[0]);

            var result = await server.CreateClient().GetAsync<TestPartnerOdooModel>();

            result.Succeed.Should().BeTrue(result.Message);
            server.ModelCalls.Should().HaveCount(2);
        }
    }
}
