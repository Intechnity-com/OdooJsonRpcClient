using System;
using System.Net.Http;
using System.Threading.Tasks;
using FluentAssertions;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Request;
using Xunit;

namespace OdooJsonRpcClient.Tests.Client
{
    /// <summary>
    /// Called against a closed local port. Short timeout keeps the tests fast on Windows,
    /// where a refused local connection is retried for ~2 seconds.
    /// </summary>
    public class OdooClientTransportTests
    {
        private static readonly OdooConfig Unreachable = new OdooConfig("http://127.0.0.1:1", "db", "user", "pass", TimeSpan.FromMilliseconds(200));

        [Fact]
        public async Task Call_and_deserialize_returns_failed_result_when_server_is_unreachable()
        {
            var result = await new OdooClient(Unreachable).CallAndDeserializeAsync<object>(OdooRequestModel.Version(Unreachable));

            result.Failed.Should().BeTrue();
        }

        [Fact]
        public async Task Call_async_throws_transport_errors()
        {
            Func<Task> act = () => new OdooClient(Unreachable).CallAsync(OdooRequestModel.Version(Unreachable));

            await act.Should().ThrowAsync<HttpRequestException>();
        }
    }
}
