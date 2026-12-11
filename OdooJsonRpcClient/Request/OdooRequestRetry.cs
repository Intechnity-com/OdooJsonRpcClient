using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using OdooJsonRpcClient.Consts;

namespace OdooJsonRpcClient.Request
{
    /// <summary>
    /// Sends HTTP requests to Odoo and repeats read requests broken by a connection error
    /// (e.g. a kept-alive connection closed by the server), as set in <c>OdooConfig.RetryCount</c> / <c>RetryDelay</c>.
    /// Writes are never repeated - after a broken connection it is unknown whether Odoo executed them.
    /// </summary>
    internal static class OdooRequestRetry
    {
        private static readonly HashSet<string> ReadMethods = new HashSet<string>
        {
            OdooOperation.Read,
            OdooOperation.Search,
            OdooOperation.SearchRead,
            OdooOperation.WebSearchRead,
            OdooOperation.SearchCount,
            OdooOperation.FieldsGet,
            OdooOperation.NameGet,
            OdooOperation.NameSearch,
            OdooOperation.GetMetadata,
            OdooOperation.ReadGroup,
            OdooOperation.DefaultGet,
            OdooOperation.CheckAccessRights,
            OdooOperation.ContextGet
        };

        /// <summary>
        /// Sends the message created by <paramref name="createMessage"/> (a new one for every attempt - a sent message cannot be sent again).
        /// </summary>
        public static async Task<HttpResponseMessage> SendAsync(HttpClient httpClient, OdooRequestModel request, Func<HttpRequestMessage> createMessage, CancellationToken cancellationToken)
        {
            var retries = IsRead(request) ? Math.Max(0, request.Config?.RetryCount ?? 0) : 0;
            for (var attempt = 0; ; attempt++)
            {
                var message = createMessage();
                try
                {
                    return await httpClient.SendAsync(message, cancellationToken).ConfigureAwait(false);
                }
                catch (Exception e) when (attempt < retries && IsConnectionError(e) && !cancellationToken.IsCancellationRequested)
                {
                    message.Dispose();
                    await Task.Delay(request.Config.RetryDelay, cancellationToken).ConfigureAwait(false);
                }
            }
        }

        /// <summary>Request only reads data: login, version, database list or a read ORM method.</summary>
        public static bool IsRead(OdooRequestModel request)
        {
            var requestParams = request.Params;
            switch (requestParams.Service)
            {
                case OdooService.Common:
                    return true;
                case OdooService.Db:
                    return requestParams.Method == OdooServiceMethod.List;
                case OdooService.Object:
                    return requestParams.Args.Length > 4 && requestParams.Args[4] is string method && ReadMethods.Contains(method);
                default:
                    return false;
            }
        }

        /// <summary>Connection broken or refused - the request did not get an answer (not a timeout nor an Odoo error).</summary>
        public static bool IsConnectionError(Exception exception)
        {
            return exception is HttpRequestException || exception is IOException;
        }
    }
}
