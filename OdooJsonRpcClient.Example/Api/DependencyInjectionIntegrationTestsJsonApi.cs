using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using OdooJsonRpcClient.Shared;
using OdooJsonRpcClient.Shared.Models;
using Xunit;

namespace OdooJsonRpcClient.Example.Api
{
    /// <summary>
    /// AddOdooClient (OdooJsonRpcClient.DependencyInjection) on Odoo 19 (docker/odoo19) with the JSON API.
    /// </summary>
    public class DependencyInjectionIntegrationTestsJsonApi : RequestTestBase
    {
        [Fact]
        public async Task Injected_repository_reads_records_with_includes()
        {
            var services = new ServiceCollection();
            services.AddOdooClient(JsonApiTestConfig);
            using var provider = services.BuildServiceProvider();

            var result = await provider.GetRequiredService<IOdooRepository<IntegrationInvoiceOdooModel>>().Query()
                .Where(x => x.MoveType == "out_invoice")
                .Include(x => x.Partner)
                .Take(3)
                .ToListAsync();

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Should().NotBeEmpty().And.OnlyContain(x => x.Partner != null && x.Partner.Id == x.PartnerId);
        }
    }
}
