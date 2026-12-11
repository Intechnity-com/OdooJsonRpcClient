using System;

namespace PortaCapena.OdooJsonRpcClient.Result
{
    /// <summary>
    /// Odoo request failed where no <see cref="OdooResult{TResult}"/> can be returned, e.g. while reading
    /// <see cref="Request.OdooQueryBuilder{T}.AsAsyncEnumerable"/>.
    /// </summary>
    public class OdooRequestException : Exception
    {
        /// <summary>Error returned by Odoo or by the connection.</summary>
        public OdooError Error { get; }

        /// <summary>Creates the exception from the error of a failed result.</summary>
        /// <param name="error">Error of the failed result.</param>
        public OdooRequestException(OdooError error) : base(error?.ToString())
        {
            Error = error;
        }
    }
}
