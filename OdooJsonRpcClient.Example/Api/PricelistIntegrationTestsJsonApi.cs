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
    /// Customer price from a pricelist on Odoo 19 (docker/odoo19) with the JSON API. Common forum question: price methods of
    /// <c>product.pricelist</c> are private or change between versions - a sale order line with the pricelist gives the price.
    /// </summary>
    public class PricelistIntegrationTestsJsonApi : RequestTestBase
    {
        [Fact]
        public async Task Sale_order_line_gets_price_from_pricelist()
        {
            var partnerRepository = new OdooRepository<IntegrationPartnerOdooModel>(JsonApiTestConfig);
            var productRepository = new OdooRepository<IntegrationServiceProductOdooModel>(JsonApiTestConfig);
            var pricelistRepository = new OdooRepository<PricelistOdooModel>(JsonApiTestConfig);
            var orderRepository = new OdooRepository<IntegrationSaleOrderOdooModel>(JsonApiTestConfig);
            var orderLineRepository = new OdooRepository<IntegrationSaleOrderLineOdooModel>(JsonApiTestConfig);

            var partner = await partnerRepository.Query().Where(x => x.Name == "Test Partner PL").FirstAsync();

            partner.Succeed.Should().BeTrue(partner.Message);

            var product = OdooDictionaryModel.Create(() => new IntegrationServiceProductOdooModel
            {
                Name = "Test Pricelist Product",
                Type = "service",
                ListPrice = 100
            });
            var productId = await productRepository.CreateAsync(product);

            productId.Succeed.Should().BeTrue(productId.Message);

            var rule = OdooDictionaryModel.Create(() => new PricelistItemOdooModel
            {
                AppliedOn = "0_product_variant",
                ProductId = productId.Value,
                ComputePrice = "fixed",
                FixedPrice = 80
            });
            var pricelist = OdooDictionaryModel.Create(() => new PricelistOdooModel
            {
                Name = "Test Customer Pricelist"
            }).Add(x => x.ItemIds, OdooCommand.Create(rule));
            var pricelistId = await pricelistRepository.CreateAsync(pricelist);

            pricelistId.Succeed.Should().BeTrue(pricelistId.Message);

            long? orderId = null;
            try
            {
                var line = OdooDictionaryModel.Create(() => new IntegrationSaleOrderLineOdooModel
                {
                    ProductId = productId.Value,
                    Quantity = 1
                });
                var order = OdooDictionaryModel.Create(() => new IntegrationSaleOrderOdooModel
                {
                    PartnerId = partner.Value.Id,
                    PricelistId = pricelistId.Value
                }).Add(x => x.OrderLineIds, OdooCommand.Create(line));
                var newOrderId = await orderRepository.CreateAsync(order);

                newOrderId.Succeed.Should().BeTrue(newOrderId.Message);

                orderId = newOrderId.Value;
                var orderLine = await orderLineRepository.Query().Where(x => x.OrderId == orderId.Value).FirstAsync();

                orderLine.Succeed.Should().BeTrue(orderLine.Message);

                orderLine.Value.PriceUnit.Should().Be(80);
            }
            finally
            {
                if (orderId != null)
                    await orderRepository.DeleteAsync(orderId.Value);
                await pricelistRepository.DeleteAsync(pricelistId.Value);
                await productRepository.DeleteAsync(productId.Value);
            }
        }
    }

    [OdooTable("product.pricelist")]
    public class PricelistOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("item_ids")]
        public long[] ItemIds { get; set; }
    }

    [OdooTable("product.pricelist.item")]
    public class PricelistItemOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        /// <summary><c>3_global</c>, <c>2_product_category</c>, <c>1_product</c> (template) or <c>0_product_variant</c>.</summary>
        [OdooProperty("applied_on")]
        public string AppliedOn { get; set; }

        [OdooProperty("product_id")]
        public long? ProductId { get; set; }

        /// <summary><c>fixed</c>, <c>percentage</c> or <c>formula</c>.</summary>
        [OdooProperty("compute_price")]
        public string ComputePrice { get; set; }

        [OdooProperty("fixed_price")]
        public decimal? FixedPrice { get; set; }
    }
}
