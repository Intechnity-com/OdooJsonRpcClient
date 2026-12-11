using System;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace OdooJsonRpcClient.Request
{
    /// <summary>
    /// Major version of Odoo servers (e.g. 17 for 17.0 and saas~17.2), read once per server address.
    /// </summary>
    internal static class OdooServerVersion
    {
        /// <summary><c>web_search_read</c> with <c>specification</c> (related records in one request) exists since Odoo 17.</summary>
        public const int SpecificationSince = 17;

        private static readonly ConcurrentDictionary<string, int> MajorByUrl = new ConcurrentDictionary<string, int>();

        /// <summary>Major version, or 0 when it can not be read.</summary>
        public static async Task<int> GetMajorAsync(OdooClient client, CancellationToken cancellationToken)
        {
            var url = client.Config.ApiUrl;
            if (MajorByUrl.TryGetValue(url, out var major))
                return major;

            var version = await client.GetVersionAsync(cancellationToken).ConfigureAwait(false);
            if (version.Failed || version.Value == null)
                return 0;

            major = ParseMajor(version.Value.ServerVersionInfo, version.Value.ServerSerie);
            MajorByUrl[url] = major;
            return major;
        }

        public static int ParseMajor(object[] versionInfo, string serie)
        {
            if (versionInfo != null && versionInfo.Length > 0)
            {
                try
                {
                    return Convert.ToInt32(versionInfo[0]);
                }
                catch (Exception e) when (e is FormatException || e is InvalidCastException || e is OverflowException)
                {
                    // e.g. "saas~17" - read the number from the serie below
                }
            }

            var match = Regex.Match(serie ?? string.Empty, @"\d+");
            return match.Success ? int.Parse(match.Value) : 0;
        }
    }
}
