using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Shared;
using OdooJsonRpcClient.Shared.Models;
using Xunit;

namespace OdooJsonRpcClient.Example.Api
{
    /// <summary>
    /// Incremental sync by <c>write_date</c> on Odoo 19 (docker/odoo19) with the JSON API.
    /// Common forum problem: Odoo stores and returns datetimes in UTC (without time zone), so filters must use UTC too.
    /// </summary>
    public class SyncIntegrationTestsJsonApi : RequestTestBase
    {
        [Fact]
        public async Task Write_date_is_returned_in_utc()
        {
            var partnerRepository = new OdooRepository<IntegrationPartnerOdooModel>(JsonApiTestConfig);

            var partner = OdooDictionaryModel.Create(() => new IntegrationPartnerOdooModel { Name = "Test Sync Utc" });
            var partnerId = await partnerRepository.CreateAsync(partner);

            partnerId.Succeed.Should().BeTrue(partnerId.Message);

            try
            {
                var savedPartner = await partnerRepository.Query().ById(partnerId.Value).FirstAsync();

                savedPartner.Succeed.Should().BeTrue(savedPartner.Message);

                savedPartner.Value.WriteDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(2));
            }
            finally
            {
                await partnerRepository.DeleteAsync(partnerId.Value);
            }
        }

        [Fact]
        public async Task Records_changed_since_last_sync_can_be_read()
        {
            var partnerRepository = new OdooRepository<IntegrationPartnerOdooModel>(JsonApiTestConfig);

            var partner = OdooDictionaryModel.Create(() => new IntegrationPartnerOdooModel { Name = "Test Sync" });
            var partnerId = await partnerRepository.CreateAsync(partner);

            partnerId.Succeed.Should().BeTrue(partnerId.Message);

            try
            {
                var created = await partnerRepository.Query().ById(partnerId.Value).FirstAsync();

                created.Succeed.Should().BeTrue(created.Message);

                // write_date is returned in seconds - wait so the next change has a later one
                var lastSync = created.Value.WriteDate.Value;
                await Task.Delay(TimeSpan.FromSeconds(1.1));

                var change = OdooDictionaryModel.Create(() => new IntegrationPartnerOdooModel { Name = "Test Sync Changed" });
                var update = await partnerRepository.UpdateAsync(change, partnerId.Value);

                update.Succeed.Should().BeTrue(update.Message);

                // Odoo 15 keeps microseconds of write_date but returns seconds, so a record can match its own
                // returned write_date with > - skip records already synced (same id and write_date)
                var changedSinceLastSync = await partnerRepository.Query()
                    .Where(x => x.WriteDate > lastSync)
                    .OrderBy(x => x.WriteDate)
                    .ToListAsync();

                changedSinceLastSync.Succeed.Should().BeTrue(changedSinceLastSync.Message);

                var changed = changedSinceLastSync.Value.Single(x => x.Id == partnerId.Value);

                changed.Name.Should().Be("Test Sync Changed");
                changed.WriteDate.Should().BeAfter(lastSync);
                changedSinceLastSync.Value.Select(x => x.WriteDate).Should().BeInAscendingOrder();
            }
            finally
            {
                await partnerRepository.DeleteAsync(partnerId.Value);
            }
        }
    }
}
