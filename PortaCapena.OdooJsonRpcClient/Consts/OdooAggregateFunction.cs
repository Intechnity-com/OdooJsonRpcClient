namespace PortaCapena.OdooJsonRpcClient.Consts
{
    /// <summary>Aggregate functions of Odoo <c>read_group</c>, used as <c>field:function</c>.</summary>
    internal static class OdooAggregateFunction
    {
        public const string Sum = "sum";
        public const string Average = "avg";
        public const string Min = "min";
        public const string Max = "max";

        /// <summary>Key of the number of records in a <c>read_group</c> group (with <c>lazy=false</c>).</summary>
        public const string CountKey = "__count";
    }
}
