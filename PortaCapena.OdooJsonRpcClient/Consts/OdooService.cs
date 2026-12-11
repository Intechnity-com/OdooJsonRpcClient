namespace PortaCapena.OdooJsonRpcClient.Consts
{
    /// <summary>Services of the Odoo JSON-RPC endpoint (<c>params.service</c>).</summary>
    internal static class OdooService
    {
        public const string Common = "common";
        public const string Object = "object";
        public const string Db = "db";
    }

    /// <summary>Methods of the Odoo JSON-RPC services (<c>params.method</c>).</summary>
    internal static class OdooServiceMethod
    {
        public const string Version = "version";
        public const string Login = "login";
        public const string List = "list";
        public const string Execute = "execute";
        public const string ExecuteKw = "execute_kw";
    }
}
