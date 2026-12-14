using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using OdooJsonRpcClient.Consts;
using OdooJsonRpcClient.Shared;
using OdooJsonRpcClient.Shared.Models;
using Xunit;

namespace OdooJsonRpcClient.Example.Api
{
    /// <summary>
    /// Sum / Average / Min / Max / GroupBy (read_group) on Odoo 19 (docker/odoo19) with the JSON API.
    /// </summary>
    public class AggregateIntegrationTestsJsonApi : RequestTestBase
    {
        private OdooRepository<IntegrationInvoiceOdooModel> Repository => new OdooRepository<IntegrationInvoiceOdooModel>(JsonApiTestConfig);

        [Fact]
        public async Task Aggregates_match_values_of_records()
        {
            var invoices = await Repository.Query().Where(x => x.MoveType, OdooOperator.EqualsTo, "out_invoice").ToListAsync();

            var sum = await Repository.Query().Where(x => x.MoveType, OdooOperator.EqualsTo, "out_invoice").SumAsync(x => x.AmountTotal);
            var average = await Repository.Query().Where(x => x.MoveType, OdooOperator.EqualsTo, "out_invoice").AverageAsync(x => x.AmountTotal);
            var min = await Repository.Query().Where(x => x.MoveType, OdooOperator.EqualsTo, "out_invoice").MinAsync(x => x.AmountTotal);
            var max = await Repository.Query().Where(x => x.MoveType, OdooOperator.EqualsTo, "out_invoice").MaxAsync(x => x.AmountTotal);

            invoices.Value.Should().NotBeEmpty();
            sum.Value.Should().Be(invoices.Value.Sum(x => x.AmountTotal));
            average.Value.Should().BeApproximately(invoices.Value.Average(x => x.AmountTotal), 0.01m);
            min.Value.Should().Be(invoices.Value.Min(x => x.AmountTotal));
            max.Value.Should().Be(invoices.Value.Max(x => x.AmountTotal));
        }

        [Fact]
        public async Task Sum_of_no_records_is_zero()
        {
            var result = await Repository.Query().Where(x => x.Name, OdooOperator.EqualsTo, "no such invoice").SumAsync(x => x.AmountTotal);

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Should().Be(0);
        }

        [Fact]
        public async Task Group_by_partner_matches_records()
        {
            var invoices = await Repository.Query().Where(x => x.MoveType, OdooOperator.EqualsTo, "out_invoice").ToListAsync();

            var sums = await Repository.Query().Where(x => x.MoveType, OdooOperator.EqualsTo, "out_invoice").GroupBy(x => x.PartnerId).SumAsync(x => x.AmountTotal);
            var counts = await Repository.Query().Where(x => x.MoveType, OdooOperator.EqualsTo, "out_invoice").GroupBy(x => x.PartnerId).CountAsync();

            sums.Succeed.Should().BeTrue(sums.Message);
            var expected = invoices.Value.GroupBy(x => x.PartnerId).Select(x => (x.Key, (long)x.Count(), x.Sum(i => i.AmountTotal)));
            sums.Value.Select(x => (x.Key, x.Count, x.Value)).Should().BeEquivalentTo(expected);
            counts.Value.Select(x => (x.Key, x.Value)).Should().BeEquivalentTo(sums.Value.Select(x => (x.Key, x.Count)));
        }

        [Fact]
        public async Task Group_by_month_matches_records()
        {
            var invoices = await Repository.Query().Where(x => x.MoveType == "out_invoice" && x.InvoiceDate != null).ToListAsync();

            invoices.Succeed.Should().BeTrue(invoices.Message);

            var months = await Repository.Query()
                .Where(x => x.MoveType == "out_invoice" && x.InvoiceDate != null)
                .GroupBy(x => x.InvoiceDate, OdooDateGroup.Month)
                .SumAsync(x => x.AmountTotal);

            months.Succeed.Should().BeTrue(months.Message);

            var expected = invoices.Value
                .GroupBy(x => x.InvoiceDate.Value.ToString("MMMM yyyy", CultureInfo.InvariantCulture))
                .Select(x => (x.Key, (long)x.Count(), x.Sum(i => i.AmountTotal)));

            invoices.Value.Should().NotBeEmpty();
            months.Value.Select(x => (x.Key, x.Count, x.Value)).Should().BeEquivalentTo(expected);
        }

        [Fact]
        public async Task Group_by_selection_returns_values()
        {
            var result = await Repository.Query().GroupBy(x => x.MoveType).CountAsync();

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Select(x => x.Key).Should().Contain("out_invoice");
            result.Value.Should().OnlyContain(x => x.Value > 0 && x.Value == x.Count);
        }
    }
}
