using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Shared;
using OdooJsonRpcClient.Shared.Models;
using Xunit;

namespace OdooJsonRpcClient.Example.Rpc
{
    /// <summary>
    /// Delivery of a confirmed sale order on Odoo 15 (docker/odoo15) with JSON-RPC.
    /// Common forum problem: <c>button_validate</c> without done quantities does not move stock (or opens a wizard).
    /// </summary>
    public class DeliveryIntegrationTestsJsonRpc : RequestTestBase
    {
        [Fact]
        public async Task Delivery_of_sale_order_can_be_validated()
        {
            var partnerRepository = new OdooRepository<IntegrationPartnerOdooModel>(TestConfig);
            var productRepository = new OdooRepository<IntegrationStockProductOdooModel>(TestConfig);
            var locationRepository = new OdooRepository<IntegrationModelDataOdooModel>(TestConfig);
            var quantRepository = new OdooRepository<IntegrationStockQuantOdooModel>(TestConfig);
            var orderRepository = new OdooRepository<IntegrationSaleOrderOdooModel>(TestConfig);
            var orderLineRepository = new OdooRepository<IntegrationSaleOrderLineOdooModel>(TestConfig);
            var pickingRepository = new OdooRepository<IntegrationPickingOdooModel>(TestConfig);
            var moveRepository = new OdooRepository<StockMoveOdooModel>(TestConfig);

            var partner = await partnerRepository.Query().Where(x => x.Name == "Test Partner PL").FirstAsync();

            partner.Succeed.Should().BeTrue(partner.Message);

            // own product, so stock is not changed by other tests running in parallel
            var product = await productRepository.Query().Where(x => x.DefaultCode == "TEST-DELIVERY").FirstOrDefaultAsync();

            product.Succeed.Should().BeTrue(product.Message);

            var productId = product.Value?.Id ?? 0;
            if (product.Value == null)
            {
                var newProduct = OdooDictionaryModel.Create(() => new IntegrationStockProductOdooModel
                {
                    Name = "Test Delivery Product",
                    DefaultCode = "TEST-DELIVERY",
                    Type = "product"
                });
                var newProductId = await productRepository.CreateAsync(newProduct);

                newProductId.Succeed.Should().BeTrue(newProductId.Message);

                productId = newProductId.Value;
            }

            var stockLocation = await locationRepository.Query()
                .Where(x => x.Module == "stock" && x.Name == "stock_location_stock")
                .FirstAsync();

            stockLocation.Succeed.Should().BeTrue(stockLocation.Message);

            var inventory = OdooDictionaryModel.Create(() => new IntegrationStockQuantOdooModel
            {
                ProductId = productId,
                LocationId = stockLocation.Value.ResId,
                InventoryQuantity = 10
            });
            var quantId = await quantRepository.CreateAsync(inventory, new OdooContext { ["inventory_mode"] = true });

            quantId.Succeed.Should().BeTrue(quantId.Message);

            var applyInventory = await quantRepository.ActionAsync<object>("action_apply_inventory", quantId.Value);

            applyInventory.Succeed.Should().BeTrue(applyInventory.Message);

            var line = OdooDictionaryModel.Create(() => new IntegrationSaleOrderLineOdooModel
            {
                ProductId = productId,
                Quantity = 2
            });
            var order = OdooDictionaryModel.Create(() => new IntegrationSaleOrderOdooModel
            {
                PartnerId = partner.Value.Id
            }).Add(x => x.OrderLineIds, OdooCommand.Create(line));
            var orderId = await orderRepository.CreateAsync(order);

            orderId.Succeed.Should().BeTrue(orderId.Message);

            var confirm = await orderRepository.ActionAsync<object>("action_confirm", orderId.Value);

            confirm.Succeed.Should().BeTrue(confirm.Message);

            var confirmedOrder = await orderRepository.Query().ById(orderId.Value).FirstAsync();

            confirmedOrder.Succeed.Should().BeTrue(confirmedOrder.Message);

            var pickingId = confirmedOrder.Value.PickingIds.Single();
            var moves = await moveRepository.Query().Where(x => x.PickingId == pickingId).ToListAsync();

            moves.Succeed.Should().BeTrue(moves.Message);

            // done quantity must be set before validation - otherwise Odoo 15 opens the immediate transfer wizard
            var move = moves.Value.Single();
            var done = OdooDictionaryModel.Create(() => new StockMoveOdooModel { QuantityDone = 2 });
            var setDone = await moveRepository.UpdateAsync(done, move.Id);

            setDone.Succeed.Should().BeTrue(setDone.Message);

            var validate = await pickingRepository.ActionAsync<object>("button_validate", pickingId);

            validate.Succeed.Should().BeTrue(validate.Message);

            var picking = await pickingRepository.Query().ById(pickingId).FirstAsync();
            var orderLine = await orderLineRepository.Query().Where(x => x.OrderId == orderId.Value).FirstAsync();
            var stock = await productRepository.Query().ById(productId).Select(x => new { x.QtyAvailable }).FirstAsync();

            picking.Succeed.Should().BeTrue(picking.Message);
            orderLine.Succeed.Should().BeTrue(orderLine.Message);
            stock.Succeed.Should().BeTrue(stock.Message);

            picking.Value.State.Should().Be("done");
            picking.Value.PickingTypeCode.Should().Be("outgoing");
            orderLine.Value.QtyDelivered.Should().Be(2);
            stock.Value.QtyAvailable.Should().Be(8);
        }

        /// <summary>stock.move of Odoo 15 - done quantity is <c>quantity_done</c> (Odoo 17+: <c>quantity</c> and <c>picked</c>).</summary>
        [OdooTable("stock.move")]
        public class StockMoveOdooModel : IOdooModel
        {
            [OdooProperty("id")]
            public long Id { get; set; }

            [OdooProperty("picking_id")]
            public long? PickingId { get; set; }

            [OdooProperty("product_uom_qty")]
            public double? Demand { get; set; }

            [OdooProperty("quantity_done")]
            public double? QuantityDone { get; set; }
        }
    }
}
