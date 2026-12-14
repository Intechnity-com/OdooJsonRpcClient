namespace OdooJsonRpcClient.Consts
{
    /// <summary>Odoo field types returned by <c>fields_get</c> (attribute <c>type</c>).</summary>
    internal static class OdooFieldType
    {
        public const string Char = "char";
        public const string Json = "json";
        public const string Text = "text";
        public const string Html = "html";
        public const string Binary = "binary";
        public const string Selection = "selection";
        public const string Boolean = "boolean";
        public const string Integer = "integer";
        public const string Float = "float";
        public const string Monetary = "monetary";
        public const string Date = "date";
        public const string Datetime = "datetime";
        public const string Many2One = "many2one";
        public const string Many2OneReference = "many2one_reference";
        public const string One2Many = "one2many";
        public const string Many2Many = "many2many";
        public const string One2One = "one2one";
        public const string Related = "related";
        public const string Properties = "properties";
        public const string PropertiesDefinition = "properties_definition";
    }
}
