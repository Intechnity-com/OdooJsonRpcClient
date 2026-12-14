namespace OdooJsonRpcClient.Consts
{
    /// <summary>Names of Odoo fields, method arguments and <c>web_search_read</c> keys.</summary>
    internal static class OdooArgument
    {
        public const string Id = "id";
        public const string Ids = "ids";
        public const string DisplayName = "display_name";
        public const string Name = "name";
        public const string Domain = "domain";
        public const string Fields = "fields";
        public const string AllFields = "allfields";
        public const string Attributes = "attributes";
        public const string Type = "type";
        public const string Selection = "selection";
        public const string Offset = "offset";
        public const string Limit = "limit";
        public const string Order = "order";
        public const string OrderBy = "orderby";
        public const string GroupBy = "groupby";
        public const string Lazy = "lazy";
        public const string Load = "load";
        public const string Context = "context";
        public const string Vals = "vals";
        public const string ValsList = "vals_list";
        public const string Default = "default";
        public const string Operator = "operator";
        public const string Operation = "operation";
        public const string RaiseException = "raise_exception";
        public const string Specification = "specification";
        public const string Records = "records";
    }

    /// <summary>Keys of the JSON-RPC envelope and of answers of the JSON API.</summary>
    internal static class OdooJsonRpcKey
    {
        public const string JsonRpc = "jsonrpc";
        public const string Version = "2.0";
        public const string Call = "call";
        public const string Method = "method";
        public const string Params = "params";
        public const string Id = "id";

        public const string Uid = "uid";
        public const string JsonApiVersion = "version";
        public const string JsonApiVersionInfo = "version_info";
        public const string ServerVersion = "server_version";
        public const string ServerVersionInfo = "server_version_info";
        public const string ServerSerie = "server_serie";
        public const string ProtocolVersion = "protocol_version";
    }

    /// <summary>Keys of <see cref="Models.OdooContext"/> used by the library.</summary>
    internal static class OdooContextKey
    {
        public const string Lang = "lang";
        public const string Tz = "tz";
        public const string Tag = "tag";
        public const string ActiveModel = "active_model";
        public const string ActiveTest = "active_test";
        public const string DefaultIsCompany = "default_is_company";
        public const string ForceCompany = "force_company";
        public const string AllowedCompanyIds = "allowed_company_ids";
    }
}
