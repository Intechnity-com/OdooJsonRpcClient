using System.Net.Http;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.DependencyInjection
{
    /// <summary>
    /// <see cref="IOdooClientFactory"/> using the named HttpClient registered by <c>AddOdooClient</c>.
    /// </summary>
    internal sealed class OdooClientFactory : IOdooClientFactory
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly OdooConfig _config;
        private readonly string _httpClientName;

        public OdooClientFactory(IHttpClientFactory httpClientFactory, OdooConfig config, string httpClientName)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
            _httpClientName = httpClientName;
        }

        public OdooClient Create(string userName, string password)
        {
            return new OdooClient(_config.WithUser(userName, password), _httpClientFactory.CreateClient(_httpClientName));
        }
    }
}
