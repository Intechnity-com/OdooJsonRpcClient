namespace PortaCapena.OdooJsonRpcClient.Models
{
    /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="OdooGroup"]/*'/>
    public class OdooGroup<TKey, TValue>
    {
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="OdooGroup.Key"]/*'/>
        public TKey Key { get; }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="OdooGroup.Count"]/*'/>
        public long Count { get; }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="OdooGroup.Value"]/*'/>
        public TValue Value { get; }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="OdooGroup.ctor"]/*'/>
        public OdooGroup(TKey key, long count, TValue value)
        {
            Key = key;
            Count = count;
            Value = value;
        }
    }
}
