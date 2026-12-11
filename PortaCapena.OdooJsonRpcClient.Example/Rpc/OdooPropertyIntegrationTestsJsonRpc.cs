using System.Threading.Tasks;
using FluentAssertions;
using PortaCapena.OdooJsonRpcClient.Consts;
using PortaCapena.OdooJsonRpcClient.Shared;
using PortaCapena.OdooJsonRpcClient.Shared.Models;
using Xunit;

namespace PortaCapena.OdooJsonRpcClient.Example.Rpc
{
    /// <summary>
    /// Model with [OdooProperty] only (no Newtonsoft attributes) on Odoo 15 (docker/odoo15) with the JSON-RPC API.
    /// </summary>
    public class OdooPropertyIntegrationTestsJsonRpc : RequestTestBase
    {
        [Fact]
        public async Task Partner_is_created_read_with_include_and_deleted()
        {
            var repository = new OdooRepository<IntegrationOdooPropertyPartnerModel>(TestConfig);
            var country = await new OdooRepository<IntegrationCountryOdooModel>(TestConfig).Query()
                .Where(x => x.Code, OdooOperator.EqualsTo, "PL")
                .FirstAsync();

            var created = await repository.CreateAsync(new IntegrationOdooPropertyPartnerCreateModel { Name = "OdooProperty test", Email = "odoo-property@example.com", CountryId = country.Value.Id, Note = "not sent" });
            created.Succeed.Should().BeTrue(created.Message);

            try
            {
                var partner = await repository.Query()
                    .ById(created.Value)
                    .Include(x => x.Country)
                    .FirstAsync();

                partner.Succeed.Should().BeTrue(partner.Message);
                partner.Value.Name.Should().Be("OdooProperty test");
                partner.Value.Email.Should().Be("odoo-property@example.com");
                partner.Value.Country.Code.Should().Be("PL");
            }
            finally
            {
                (await repository.DeleteAsync(created.Value)).Succeed.Should().BeTrue();
            }
        }
    }
}
