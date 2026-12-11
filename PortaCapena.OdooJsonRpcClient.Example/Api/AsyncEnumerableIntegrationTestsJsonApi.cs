using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using PortaCapena.OdooJsonRpcClient.Shared;
using PortaCapena.OdooJsonRpcClient.Shared.Models;
using Xunit;

namespace PortaCapena.OdooJsonRpcClient.Example.Api
{
    /// <summary>
    /// AsAsyncEnumerable (reading page by page) on Odoo 19 (docker/odoo19) with the JSON API.
    /// </summary>
    public class AsyncEnumerableIntegrationTestsJsonApi : RequestTestBase
    {
        private OdooRepository<IntegrationPartnerOdooModel> Repository => new OdooRepository<IntegrationPartnerOdooModel>(JsonApiTestConfig);

        [Fact]
        public async Task Pages_by_id_return_all_records()
        {
            var expected = await Repository.Query().ToListAsync();

            var ids = new List<long>();
            await foreach (var partner in Repository.Query().AsAsyncEnumerable(pageSize: 3))
                ids.Add(partner.Id);

            ids.Should().Equal(expected.Value.Select(x => x.Id).OrderBy(x => x)).And.HaveCountGreaterThan(3);
        }

        [Fact]
        public async Task Pages_by_offset_keep_order_and_load_includes()
        {
            var expected = await Repository.Query().Where(x => x.CountryId != null).OrderBy(x => x.Name).ThenOrderBy(x => x.Id).ToListAsync();

            var partners = new List<IntegrationPartnerOdooModel>();
            await foreach (var partner in Repository.Query().Where(x => x.CountryId != null).OrderBy(x => x.Name).ThenOrderBy(x => x.Id).Include(x => x.Country).AsAsyncEnumerable(pageSize: 2))
                partners.Add(partner);

            partners.Select(x => x.Id).Should().Equal(expected.Value.Select(x => x.Id)).And.HaveCountGreaterThan(2);
            partners.Should().OnlyContain(x => x.Country != null && x.Country.Id == x.CountryId);
        }
    }
}
