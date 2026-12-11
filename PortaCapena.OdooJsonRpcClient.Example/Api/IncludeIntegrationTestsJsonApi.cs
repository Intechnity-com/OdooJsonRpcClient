using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using PortaCapena.OdooJsonRpcClient.Consts;
using PortaCapena.OdooJsonRpcClient.Shared;
using PortaCapena.OdooJsonRpcClient.Shared.Models;
using Xunit;

namespace PortaCapena.OdooJsonRpcClient.Example.Api
{
    /// <summary>
    /// Include / ThenInclude on Odoo 19 (docker/odoo19) with the JSON API.
    /// </summary>
    public class IncludeIntegrationTestsJsonApi : RequestTestBase
    {
        [Fact]
        public async Task Invoices_are_returned_with_partner_country_and_lines()
        {
            var result = await new OdooRepository<IntegrationInvoiceOdooModel>(JsonApiTestConfig).Query()
                .Where(x => x.MoveType, OdooOperator.EqualsTo, "out_invoice")
                .Include(x => x.Partner).ThenInclude(x => x.Country)
                .Include(x => x.InvoiceLines)
                .Take(5)
                .ToListAsync();

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Should().NotBeEmpty();
            foreach (var invoice in result.Value)
            {
                invoice.Partner.Id.Should().Be(invoice.PartnerId.Value);
                (invoice.Partner.Country?.Id).Should().Be(invoice.Partner.CountryId);
                invoice.InvoiceLines.Select(x => x.Id).Should().Equal(invoice.InvoiceLineIds);
                invoice.InvoiceLines.Should().OnlyContain(x => x.MoveId == invoice.Id);
            }
            result.Value.Select(x => x.Partner.Country).Should().Contain(x => x != null);
        }

        [Fact]
        public async Task Include_works_with_select()
        {
            var result = await new OdooRepository<IntegrationInvoiceOdooModel>(JsonApiTestConfig).Query()
                .Where(x => x.MoveType, OdooOperator.EqualsTo, "out_invoice")
                .Select(x => new { x.Name })
                .Include(x => x.Partner)
                .FirstAsync();

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Partner.Name.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Invoice_lines_can_be_filtered_ordered_and_taken_for_every_invoice()
        {
            var result = await new OdooRepository<IntegrationInvoiceOdooModel>(JsonApiTestConfig).Query()
                .Where(x => x.MoveType, OdooOperator.EqualsTo, "out_invoice")
                .Include(x => x.InvoiceLines, q => q
                    .Where(x => x.PriceUnit, OdooOperator.GreaterThan, 0)
                    .OrderByDescending(x => x.Id)
                    .Skip(1).Take(1))
                .Take(10)
                .ToListAsync();

            result.Succeed.Should().BeTrue(result.Message);
            var allLines = await new OdooRepository<IntegrationMoveLineOdooModel>(JsonApiTestConfig).Query()
                .ByIds(result.Value.SelectMany(x => x.InvoiceLineIds).ToArray())
                .ToListAsync();
            foreach (var invoice in result.Value)
            {
                var expected = allLines.Value
                    .Where(x => invoice.InvoiceLineIds.Contains(x.Id) && x.PriceUnit > 0)
                    .OrderByDescending(x => x.Id)
                    .Skip(1).Take(1)
                    .Select(x => x.Id);
                invoice.InvoiceLines.Select(x => x.Id).Should().Equal(expected);
            }
            result.Value.Should().Contain(x => x.InvoiceLines.Length == 1);
        }

        [Fact]
        public async Task Line_taxes_can_be_filtered_ordered_and_taken_for_every_line()
        {
            var result = await new OdooRepository<IntegrationInvoiceOdooModel>(JsonApiTestConfig).Query()
                .Where(x => x.MoveType, OdooOperator.EqualsTo, "out_invoice")
                .Include(x => x.InvoiceLines)
                .ThenInclude(x => x.Taxes, q => q
                    .Where(x => x.TypeTaxUse, OdooOperator.EqualsTo, "sale")
                    .OrderByDescending(x => x.Id)
                    .Take(1))
                .Take(10)
                .ToListAsync();

            result.Succeed.Should().BeTrue(result.Message);
            var lines = result.Value.SelectMany(x => x.InvoiceLines).ToArray();
            var allTaxes = await new OdooRepository<IntegrationTaxOdooModel>(JsonApiTestConfig).Query()
                .ByIds(lines.SelectMany(x => x.TaxIds).Distinct().ToArray())
                .ToListAsync();
            foreach (var line in lines)
            {
                var expected = allTaxes.Value
                    .Where(x => line.TaxIds.Contains(x.Id) && x.TypeTaxUse == "sale")
                    .OrderByDescending(x => x.Id)
                    .Take(1)
                    .Select(x => x.Id);
                line.Taxes.Select(x => x.Id).Should().Equal(expected);
            }
            lines.Should().Contain(x => x.Taxes.Length == 1);
        }
        [Fact]
        public async Task Where_through_navigation_filters_by_related_record_field()
        {
            var repository = new OdooRepository<IntegrationInvoiceOdooModel>(JsonApiTestConfig);
            var sample = await repository.Query()
                .Where(x => x.MoveType, OdooOperator.EqualsTo, "out_invoice")
                .Include(x => x.Partner).ThenInclude(x => x.Country)
                .ToListAsync();
            var code = sample.Value.Select(x => x.Partner.Country?.Code).First(x => x != null);

            var result = await repository.Query()
                .Where(x => x.MoveType, OdooOperator.EqualsTo, "out_invoice")
                .Where(x => x.Partner.Country.Code, OdooOperator.EqualsTo, code)
                .Include(x => x.Partner).ThenInclude(x => x.Country)
                .ToListAsync();

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Should().NotBeEmpty().And.OnlyContain(x => x.Partner.Country.Code == code);
            result.Value.Length.Should().Be(sample.Value.Count(x => x.Partner.Country?.Code == code));
        }
    }
}
