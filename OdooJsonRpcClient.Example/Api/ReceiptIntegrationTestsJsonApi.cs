using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Shared;
using OdooJsonRpcClient.Shared.Models;
using Xunit;

namespace OdooJsonRpcClient.Example.Api
{
    /// <summary>
    /// Receipt of a confirmed purchase order on Odoo 19 (docker/odoo19) with the JSON API:
    /// <c>button_confirm</c> creates the receipt, quantity is picked on its move, then <c>button_validate</c>.
    /// </summary>
    public class ReceiptIntegrationTestsJsonApi : RequestTestBase
    {
        [Fact]
        public async Task Receipt_of_purchase_order_can_be_validated()
        {
            var partnerRepository = new OdooRepository<IntegrationPartnerOdooModel>(JsonApiTestConfig);
            var productRepository = new OdooRepository<IntegrationStockProductOdooModel>(JsonApiTestConfig);
            var orderRepository = new OdooRepository<IntegrationPurchaseOrderOdooModel>(JsonApiTestConfig);
            var orderLineRepository = new OdooRepository<IntegrationPurchaseOrderLineOdooModel>(JsonApiTestConfig);
            var pickingRepository = new OdooRepository<IntegrationPickingOdooModel>(JsonApiTestConfig);
            var moveRepository = new OdooRepository<StockMoveOdooModel>(JsonApiTestConfig);

            var partner = await partnerRepository.Query().Where(x => x.Name == "Test Partner PL").FirstAsync();

            partner.Succeed.Should().BeTrue(partner.Message);

            // own product, so stock is not changed by other tests running in parallel
            var product = await productRepository.Query().Where(x => x.DefaultCode == "TEST-RECEIPT").FirstOrDefaultAsync();

            product.Succeed.Should().BeTrue(product.Message);

            var productId = product.Value?.Id ?? 0;
            if (product.Value == null)
            {
                var newProduct = OdooDictionaryModel.Create(() => new IntegrationStockProductOdooModel
                {
                    Name = "Test Receipt Product",
                    DefaultCode = "TEST-RECEIPT",
                    Type = "consu",
                    IsStorable = true
                });
                var newProductId = await productRepository.CreateAsync(newProduct);

                newProductId.Succeed.Should().BeTrue(newProductId.Message);

                productId = newProductId.Value;
            }

            var stockBefore = await productRepository.Query().ById(productId).Select(x => new { x.QtyAvailable }).FirstAsync();

            stockBefore.Succeed.Should().BeTrue(stockBefore.Message);

            var line = OdooDictionaryModel.Create(() => new IntegrationPurchaseOrderLineOdooModel
            {
                Name = "Test Receipt Product",
                ProductId = productId,
                Quantity = 3,
                PriceUnit = 7
            });
            var order = OdooDictionaryModel.Create(() => new IntegrationPurchaseOrderOdooModel
            {
                PartnerId = partner.Value.Id
            }).Add(x => x.OrderLineIds, OdooCommand.Create(line));
            var orderId = await orderRepository.CreateAsync(order);

            orderId.Succeed.Should().BeTrue(orderId.Message);

            var confirm = await orderRepository.ActionAsync<object>("button_confirm", orderId.Value);

            confirm.Succeed.Should().BeTrue(confirm.Message);

            var confirmedOrder = await orderRepository.Query().ById(orderId.Value).FirstAsync();

            confirmedOrder.Succeed.Should().BeTrue(confirmedOrder.Message);

            var pickingId = confirmedOrder.Value.PickingIds.Single();
            var moves = await moveRepository.Query().Where(x => x.PickingId == pickingId).ToListAsync();

            moves.Succeed.Should().BeTrue(moves.Message);

            // quantity must be picked before validation (Odoo 17+)
            var move = moves.Value.Single();
            var done = OdooDictionaryModel.Create(() => new StockMoveOdooModel { Quantity = 3, Picked = true });
            var setDone = await moveRepository.UpdateAsync(done, move.Id);

            setDone.Succeed.Should().BeTrue(setDone.Message);

            var validate = await pickingRepository.ActionAsync<object>("button_validate", pickingId);

            validate.Succeed.Should().BeTrue(validate.Message);

            var picking = await pickingRepository.Query().ById(pickingId).FirstAsync();
            var orderLine = await orderLineRepository.Query().Where(x => x.OrderId == orderId.Value).FirstAsync();
            var stockAfter = await productRepository.Query().ById(productId).Select(x => new { x.QtyAvailable }).FirstAsync();

            picking.Succeed.Should().BeTrue(picking.Message);
            orderLine.Succeed.Should().BeTrue(orderLine.Message);
            stockAfter.Succeed.Should().BeTrue(stockAfter.Message);

            confirmedOrder.Value.State.Should().Be("purchase");
            picking.Value.State.Should().Be("done");
            picking.Value.PickingTypeCode.Should().Be("incoming");
            orderLine.Value.QtyReceived.Should().Be(3);
            stockAfter.Value.QtyAvailable.Should().Be(stockBefore.Value.QtyAvailable + 3);
        }

        /// <summary>stock.move of Odoo 17+ - done quantity is <c>quantity</c> with <c>picked</c> (Odoo 15: <c>quantity_done</c>).</summary>
        [OdooTable("stock.move")]
        public class StockMoveOdooModel : IOdooModel
        {
            [OdooProperty("id")]
            public long Id { get; set; }

            [OdooProperty("picking_id")]
            public long? PickingId { get; set; }

            [OdooProperty("product_uom_qty")]
            public double? Demand { get; set; }

            [OdooProperty("quantity")]
            public double? Quantity { get; set; }

            [OdooProperty("picked")]
            public bool? Picked { get; set; }
        }
    }
}
