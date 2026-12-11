using System.Collections.Concurrent;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using OdooJsonRpcClient.Consts;
using OdooJsonRpcClient.Shared;
using OdooJsonRpcClient.Shared.Models;
using Xunit;

namespace OdooJsonRpcClient.Example.Api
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

        /// <summary>Counts requests of the client, by Odoo method (last part of the JSON API url).</summary>
        private sealed class RequestCounter : DelegatingHandler
        {
            public readonly ConcurrentBag<string> Methods = new ConcurrentBag<string>();

            public RequestCounter() : base(new HttpClientHandler()) { }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Methods.Add(request.RequestUri.Segments.Last());
                return base.SendAsync(request, cancellationToken);
            }
        }

        [Fact]
        public async Task Includes_are_read_in_one_request_like_in_separate_requests()
        {
            var counter = new RequestCounter();
            var oneRequest = await new OdooRepository<IntegrationInvoiceOdooModel>(JsonApiTestConfig, new HttpClient(counter)).Query()
                .Where(x => x.MoveType == "out_invoice")
                .Include(x => x.Partner).ThenInclude(x => x.Country)
                .Include(x => x.InvoiceLines, q => q.OrderByDescending(l => l.PriceUnit).Take(2)).ThenInclude(x => x.Taxes)
                .ToListAsync();

            // include filter is not supported by web_search_read specification - related records are read in separate requests
            var separateRequests = await new OdooRepository<IntegrationInvoiceOdooModel>(JsonApiTestConfig).Query()
                .Where(x => x.MoveType == "out_invoice")
                .Include(x => x.Partner, selectSimplifiedModel: true).ThenInclude(x => x.Country)
                .Include(x => x.InvoiceLines, q => q.Where(l => l.Id > 0).OrderByDescending(l => l.PriceUnit).ThenOrderBy(l => l.Id).Take(2)).ThenInclude(x => x.Taxes)
                .ToListAsync();

            oneRequest.Succeed.Should().BeTrue(oneRequest.Message);
            // besides login (context_get) and server version, read once per server
            counter.Methods.Where(x => x != "context_get" && x != "version").Should().Equal("web_search_read");
            oneRequest.Value.Should().NotBeEmpty();
            oneRequest.Value.Should().BeEquivalentTo(separateRequests.Value, o => o.Excluding(x => x.InvoiceLineIds).WithStrictOrdering());
            oneRequest.Value.Select(x => x.InvoiceLineIds.OrderBy(id => id)).Should().BeEquivalentTo(separateRequests.Value.Select(x => x.InvoiceLineIds.OrderBy(id => id)));
        }
    }
}
