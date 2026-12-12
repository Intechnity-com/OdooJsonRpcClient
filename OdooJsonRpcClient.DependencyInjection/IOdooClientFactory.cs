namespace OdooJsonRpcClient.DependencyInjection
{
    /// <summary>
    /// Creates <see cref="OdooClient"/> for any Odoo user, with settings registered by <c>AddOdooClient</c>
    /// and HttpClient from IHttpClientFactory, e.g. when each request of a web app runs as the signed-in user.
    /// </summary>
    public interface IOdooClientFactory
    {
        /// <summary>
        /// Creates client for given user; other settings are copied from the registered config (see <see cref="Models.OdooConfig.WithUser"/>).
        /// </summary>
        /// <param name="userName">Login of the Odoo user.</param>
        /// <param name="password">Password or API key of the Odoo user.</param>
        /// <returns>New client. Use it as is or pass it to <c>new OdooRepository&lt;T&gt;(client)</c>.</returns>
        OdooClient Create(string userName, string password);
    }
}
