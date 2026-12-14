using OdooJsonRpcClient.Attributes;

namespace OdooJsonRpcClient.Consts
{
    /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="OdooDateGroup"]/*'/>
    public enum OdooDateGroup
    {
        /// <summary>Groups by day (<c>field:day</c>).</summary>
        [OdooEnum("day")]
        Day = 0,

        /// <summary>Groups by week (<c>field:week</c>).</summary>
        [OdooEnum("week")]
        Week = 1,

        /// <summary>Groups by month (<c>field:month</c>), e.g. <c>December 2026</c>.</summary>
        [OdooEnum("month")]
        Month = 2,

        /// <summary>Groups by quarter (<c>field:quarter</c>).</summary>
        [OdooEnum("quarter")]
        Quarter = 3,

        /// <summary>Groups by year (<c>field:year</c>).</summary>
        [OdooEnum("year")]
        Year = 4
    }
}
