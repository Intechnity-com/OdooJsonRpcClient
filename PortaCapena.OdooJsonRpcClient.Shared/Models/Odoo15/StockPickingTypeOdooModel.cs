using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;
using System;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("stock.picking.type")]
    public class StockPickingTypeOdooModel : IOdooModel
    {

        // required
        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("color")]
        public int? Color { get; set; }

        [OdooProperty("sequence")]
        public int? Sequence { get; set; }

        // ir.sequence
        [OdooProperty("sequence_id")]
        public long? SequenceId { get; set; }

        // required
        [OdooProperty("sequence_code")]
        public string SequenceCode { get; set; }

        // stock.location
        [OdooProperty("default_location_src_id")]
        public long? DefaultLocationSrcId { get; set; }

        // stock.location
        [OdooProperty("default_location_dest_id")]
        public long? DefaultLocationDestId { get; set; }

        // required
        [OdooProperty("code")]
        public string Code { get; set; }

        // stock.picking.type
        [OdooProperty("return_picking_type_id")]
        public long? ReturnPickingTypeId { get; set; }

        [OdooProperty("show_entire_packs")]
        public bool? ShowEntirePacks { get; set; }

        // stock.warehouse
        [OdooProperty("warehouse_id")]
        public long? WarehouseId { get; set; }

        [OdooProperty("active")]
        public bool? Active { get; set; }

        [OdooProperty("use_create_lots")]
        public bool? UseCreateLots { get; set; }

        [OdooProperty("use_existing_lots")]
        public bool? UseExistingLots { get; set; }

        [OdooProperty("show_operations")]
        public bool? ShowOperations { get; set; }

        [OdooProperty("show_reserved")]
        public bool? ShowReserved { get; set; }

        [OdooProperty("count_picking_draft")]
        public int? CountPickingDraft { get; set; }

        [OdooProperty("count_picking_ready")]
        public int? CountPickingReady { get; set; }

        [OdooProperty("count_picking")]
        public int? CountPicking { get; set; }

        [OdooProperty("count_picking_waiting")]
        public int? CountPickingWaiting { get; set; }

        [OdooProperty("count_picking_late")]
        public int? CountPickingLate { get; set; }

        [OdooProperty("count_picking_backorders")]
        public int? CountPickingBackorders { get; set; }

        [OdooProperty("rate_picking_late")]
        public int? RatePickingLate { get; set; }

        [OdooProperty("rate_picking_backorders")]
        public int? RatePickingBackorders { get; set; }

        [OdooProperty("barcode")]
        public string Barcode { get; set; }

        // res.company
        // required
        [OdooProperty("company_id")]
        public long CompanyId { get; set; }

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
