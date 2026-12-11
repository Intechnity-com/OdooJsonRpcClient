using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PortaCapena.OdooJsonRpcClient.Models;
using PortaCapena.OdooJsonRpcClient.Result;

namespace PortaCapena.OdooJsonRpcClient.Request
{
    /// <summary>
    /// Loads included related records into navigation properties: one Odoo <c>search_read</c> per include (for all records together),
    /// includes of one level in parallel, then nested includes on the read records.
    /// </summary>
    internal sealed class OdooIncludeLoader
    {
        private readonly OdooClient _client;
        private readonly OdooContext _context;

        public OdooIncludeLoader(OdooClient client, OdooContext context)
        {
            _client = client;
            _context = context;
        }

        /// <summary>
        /// Sets navigation properties of records in <paramref name="result"/>.
        /// Returns the same result, or failed result when reading related records failed.
        /// </summary>
        public async Task<OdooResult<TRecord[]>> LoadAsync<TRecord>(OdooResult<TRecord[]> result, OdooIncludeCollection includes, CancellationToken cancellationToken) where TRecord : class, IOdooModel
        {
            if (result.Failed || result.Value == null || includes.Count == 0)
                return result;

            // Includes of one level are read in parallel; nested includes start as soon as their parent include is read.
            var reads = includes.Select(async include =>
            {
                var ids = result.Value.SelectMany(include.GetIds).Distinct().ToArray();

                var related = ids.Length == 0
                    ? OdooResult<IOdooModel[]>.SucceedResult(new IOdooModel[0])
                    : await include.ReadAsync(_client, ids, _context, cancellationToken).ConfigureAwait(false);

                return await LoadAsync(related, include.Children, cancellationToken).ConfigureAwait(false);
            }).ToArray();
            var results = await Task.WhenAll(reads).ConfigureAwait(false);

            var failed = results.FirstOrDefault(x => x.Failed);
            if (failed != null)
                return OdooResult<TRecord[]>.FailedResult(failed);

            for (var i = 0; i < includes.Count; i++)
                includes[i].SetValues(result.Value, results[i].Value);

            return result;
        }
    }
}
