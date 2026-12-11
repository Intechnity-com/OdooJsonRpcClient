using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using PortaCapena.OdooJsonRpcClient.Shared;
using PortaCapena.OdooJsonRpcClient.Shared.Models;
using Xunit;

namespace PortaCapena.OdooJsonRpcClient.Example.Api
{
    /// <summary>
    /// Where with a C# condition on Odoo 19 (docker/odoo19) with the JSON API.
    /// </summary>
    public class WherePredicateIntegrationTestsJsonApi : RequestTestBase
    {
        private OdooRepository<IntegrationInvoiceOdooModel> Repository => new OdooRepository<IntegrationInvoiceOdooModel>(JsonApiTestConfig);

        private async Task<IntegrationInvoiceOdooModel[]> GetAllInvoicesAsync()
        {
            var result = await Repository.Query()
                .Where(x => x.MoveType == "out_invoice")
                .Include(x => x.Partner).ThenInclude(x => x.Country)
                .Include(x => x.InvoiceLines)
                .ToListAsync();
            result.Succeed.Should().BeTrue(result.Message);
            return result.Value;
        }

        [Fact]
        public async Task Condition_with_and_or_and_navigation_matches_records()
        {
            var invoices = await GetAllInvoicesAsync();
            var amount = invoices.Average(x => x.AmountTotal);

            var result = await Repository.Query()
                .Where(x => x.MoveType == "out_invoice" && (x.AmountTotal > amount || x.Partner.Country.Code == "BE") && x.PartnerId != null)
                .ToListAsync();

            result.Succeed.Should().BeTrue(result.Message);
            var expected = invoices.Where(x => (x.AmountTotal > amount || x.Partner.Country?.Code == "BE") && x.PartnerId != null).Select(x => x.Id);
            result.Value.Select(x => x.Id).Should().BeEquivalentTo(expected).And.NotBeEmpty();
        }

        [Fact]
        public async Task Contains_of_ids_matches_records()
        {
            var invoices = await GetAllInvoicesAsync();
            var ids = invoices.Take(2).Select(x => x.Id).ToArray();

            var result = await Repository.Query().Where(x => ids.Contains(x.Id)).ToListAsync();

            result.Value.Select(x => x.Id).Should().BeEquivalentTo(ids);
        }

        [Fact]
        public async Task Any_with_one_condition_matches_records()
        {
            var invoices = await GetAllInvoicesAsync();
            // Odoo 15 ignores the domain of invoice_line_ids in a field path (tax lines match too) - product names are only on invoice lines
            var name = invoices.SelectMany(x => x.InvoiceLines).OrderByDescending(x => x.PriceUnit).First().Name;

            var result = await Repository.Query()
                .Where(x => x.MoveType == "out_invoice" && x.InvoiceLines.Any(l => l.Name == name))
                .ToListAsync();

            result.Succeed.Should().BeTrue(result.Message);
            var expected = invoices.Where(x => x.InvoiceLines.Any(l => l.Name == name)).Select(x => x.Id);
            result.Value.Select(x => x.Id).Should().BeEquivalentTo(expected).And.NotBeEmpty();
        }

        [Fact]
        public async Task Any_with_more_conditions_not_any_and_all_match_records()
        {
            var invoices = await GetAllInvoicesAsync();
            var price = invoices.SelectMany(x => x.InvoiceLines).Max(x => x.PriceUnit) - 1;

            var any = await Repository.Query().Where(x => x.MoveType == "out_invoice" && x.InvoiceLines.Any(l => l.PriceUnit > price && l.Quantity > 0)).ToListAsync();
            var notAny = await Repository.Query().Where(x => x.MoveType == "out_invoice" && !x.InvoiceLines.Any(l => l.PriceUnit > price)).ToListAsync();
            var all = await Repository.Query().Where(x => x.MoveType == "out_invoice" && x.InvoiceLines.All(l => l.PriceUnit <= price)).ToListAsync();

            any.Succeed.Should().BeTrue(any.Message);
            any.Value.Select(x => x.Id).Should().BeEquivalentTo(invoices.Where(x => x.InvoiceLines.Any(l => l.PriceUnit > price && l.Quantity > 0)).Select(x => x.Id)).And.NotBeEmpty();
            var expectedNotAny = invoices.Where(x => !x.InvoiceLines.Any(l => l.PriceUnit > price)).Select(x => x.Id);
            notAny.Value.Select(x => x.Id).Should().BeEquivalentTo(expectedNotAny).And.NotBeEmpty();
            all.Value.Select(x => x.Id).Should().BeEquivalentTo(expectedNotAny);
        }
    }
}
