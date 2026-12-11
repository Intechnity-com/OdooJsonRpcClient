using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PortaCapena.OdooJsonRpcClient.Models;
using PortaCapena.OdooJsonRpcClient.Result;

namespace PortaCapena.OdooJsonRpcClient.Request
{
    /// <summary>
    /// Loads included related records into navigation properties: one Odoo <c>search_read</c> per include (for all records together),
    /// then nested includes on the read records.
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
        public async Task<OdooResult<TRecord[]>> LoadAsync<TRecord>(OdooResult<TRecord[]> result, OdooIncludeCollection includes, CancellationToken cancellationToken) where TRecord : IOdooModel
        {
            if (result.Failed || result.Value == null || includes.Count == 0)
                return result;

            foreach (var include in includes)
            {
                var ids = result.Value.SelectMany(x => include.GetIds(x)).Distinct().ToArray();

                var related = ids.Length == 0
                    ? OdooResult<IOdooModel[]>.SucceedResult(new IOdooModel[0])
                    : await include.ReadAsync(_client, ids, _context, cancellationToken).ConfigureAwait(false);

                related = await LoadAsync(related, include.Children, cancellationToken).ConfigureAwait(false);
                if (related.Failed)
                    return OdooResult<TRecord[]>.FailedResult(related);

                include.SetValues(result.Value.Cast<object>(), related.Value);
            }

            return result;
        }
    }
}
