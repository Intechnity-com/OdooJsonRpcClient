using System;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("account.payment.term")]
    public class AccountPaymentTermOdooModel : IOdooModel
    {

        // required
        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("active")]
        public bool? Active { get; set; }

        [OdooProperty("note")]
        public string Note { get; set; }

        // account.payment.term.line
        [OdooProperty("line_ids")]
        public long[] LineIds { get; set; }

        // res.company
        [OdooProperty("company_id")]
        public long? CompanyId { get; set; }

        // required
        [OdooProperty("sequence")]
        public int Sequence { get; set; }

        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("display_name")]
        public string DisplayName { get; set; }

        // res.users
        [OdooProperty("create_uid")]
        public long? CreateUid { get; set; }

        [OdooProperty("create_date")]
        public DateTime? CreateDate { get; set; }

        // res.users
        [OdooProperty("write_uid")]
        public long? WriteUid { get; set; }

        [OdooProperty("write_date")]
        public DateTime? WriteDate { get; set; }

        [OdooProperty("__last_update")]
        public DateTime? LastUpdate { get; set; }
    }

}