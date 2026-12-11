using System.Threading.Tasks;
using FluentAssertions;
using PortaCapena.OdooJsonRpcClient.Consts;
using PortaCapena.OdooJsonRpcClient.Models;
using PortaCapena.OdooJsonRpcClient.Shared;
using PortaCapena.OdooJsonRpcClient.Shared.Models;
using Xunit;

namespace PortaCapena.OdooJsonRpcClient.Example.Api
{
    /// <summary>
    /// Posting a draft invoice on Odoo 19 (docker/odoo19) with the JSON API (issue #73).
    /// </summary>
    public class InvoicePostIntegrationTestsJsonApi : RequestTestBase
    {
        [Fact]
        public async Task Draft_invoice_can_be_posted()
        {
            var partner = await new OdooRepository<IntegrationPartnerOdooModel>(JsonApiTestConfig).Query()
                .Where(x => x.Name, OdooOperator.EqualsTo, "Test Partner PL")
                .FirstAsync();
            var repository = new OdooRepository<IntegrationInvoiceOdooModel>(JsonApiTestConfig);
            var invoiceId = await repository.CreateAsync(OdooDictionaryModel.Create(() => new IntegrationInvoiceOdooModel
            {
                MoveType = "out_invoice",
                PartnerId = partner.Value.Id
            }).Add(x => x.InvoiceLineIds, OdooCommand.Create(new OdooDictionaryModel { { "name", "Test line" }, { "quantity", 1 }, { "price_unit", 10 } })));
            try
            {
                var draft = await repository.Query().ById(invoiceId.Value).Select(x => new { x.State }).FirstAsync();

                var post = await repository.ActionAsync<object>("action_post", invoiceId.Value);
                var posted = await repository.Query().ById(invoiceId.Value).Select(x => new { x.State, x.Name }).FirstAsync();

                invoiceId.Succeed.Should().BeTrue(invoiceId.Message);
                draft.Value.State.Should().Be("draft");
                post.Succeed.Should().BeTrue(post.Message);
                posted.Value.State.Should().Be("posted");
                posted.Value.Name.Should().StartWith("INV/");
            }
            finally
            {
                await repository.ActionAsync<object>("button_draft", invoiceId.Value);
                await repository.DeleteAsync(invoiceId.Value);
            }
        }

        [Fact]
        public async Task Invoice_line_gets_taxes_set_with_command()
        {
            // discussion #91 - many2many fields (tax_ids) are written with commands, e.g. OdooCommand.Set
            var partner = await new OdooRepository<IntegrationPartnerOdooModel>(JsonApiTestConfig).Query()
                .Where(x => x.Name, OdooOperator.EqualsTo, "Test Partner PL")
                .FirstAsync();
            var repository = new OdooRepository<IntegrationInvoiceOdooModel>(JsonApiTestConfig);
            var invoiceId = (await repository.CreateAsync(OdooDictionaryModel.Create(() => new IntegrationInvoiceOdooModel
            {
                MoveType = "out_invoice",
                PartnerId = partner.Value.Id
            }))).Value;
            try
            {
                var companyId = (await repository.Query().ById(invoiceId).FirstAsync()).Value.CompanyId;
                var tax = await new OdooRepository<IntegrationTaxOdooModel>(JsonApiTestConfig).Query()
                    .Where(x => x.TypeTaxUse, OdooOperator.EqualsTo, "sale")
                    .Where(x => x.CompanyId, OdooOperator.EqualsTo, companyId)
                    .FirstAsync();
                tax.Succeed.Should().BeTrue(tax.Message);

                var update = await repository.UpdateAsync(OdooDictionaryModel.Create<IntegrationInvoiceOdooModel>(x => x.InvoiceLineIds, OdooCommand.Create(
                    OdooDictionaryModel.Create(() => new IntegrationMoveLineOdooModel
                    {
                        Name = "Taxed line",
                        Quantity = 1,
                        PriceUnit = 100
                    }).Add(x => x.TaxIds, OdooCommand.Set(tax.Value.Id)))), invoiceId);
                var line = await new OdooRepository<IntegrationMoveLineOdooModel>(JsonApiTestConfig).Query()
                    .Where(x => x.MoveId, OdooOperator.EqualsTo, invoiceId)
                    .Where(x => x.Name, OdooOperator.EqualsTo, "Taxed line")
                    .FirstAsync();

                update.Succeed.Should().BeTrue(update.Message);
                line.Succeed.Should().BeTrue(line.Message);
                line.Value.TaxIds.Should().Equal(tax.Value.Id);
            }
            finally
            {
                await repository.DeleteAsync(invoiceId);
            }
        }
    }
}
