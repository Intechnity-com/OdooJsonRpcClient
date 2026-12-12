using System.Net.Http;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Request
{
    /// <summary>
    /// Carries the <see cref="OdooConfig"/> of the client on the HTTP request, so the certificate check
    /// (<see cref="OdooConfig.ValidateServerCertificate"/>) uses the settings of the client that sent it.
    /// </summary>
    internal static class OdooHttpRequestConfig
    {
        private const string Key = "OdooJsonRpcClient.OdooConfig";

#if NET5_0_OR_GREATER
        private static readonly HttpRequestOptionsKey<OdooConfig> OptionsKey = new HttpRequestOptionsKey<OdooConfig>(Key);

        public static void Set(HttpRequestMessage message, OdooConfig config) => message.Options.Set(OptionsKey, config);

        public static OdooConfig Get(HttpRequestMessage message) => message != null && message.Options.TryGetValue(OptionsKey, out var config) ? config : null;
#else
        public static void Set(HttpRequestMessage message, OdooConfig config) => message.Properties[Key] = config;

        public static OdooConfig Get(HttpRequestMessage message) => message != null && message.Properties.TryGetValue(Key, out var config) ? config as OdooConfig : null;
#endif
    }
}
