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
    /// Multi-company on Odoo 19 (docker/odoo19) with the JSON API. Common forum problem: requests run in the default company
    /// of the user - records of other companies are hidden and can not be created until the company is in <c>allowed_company_ids</c>.
    /// </summary>
    public class MultiCompanyIntegrationTestsJsonApi : RequestTestBase
    {
        [Fact]
        public async Task Records_of_other_company_need_it_in_context()
        {
            var companyRepository = new OdooRepository<CompanyOdooModel>(JsonApiTestConfig);
            var partnerRepository = new OdooRepository<IntegrationPartnerOdooModel>(JsonApiTestConfig);

            var mainCompany = await companyRepository.Query().Where(x => x.Name == "My Company (San Francisco)").FirstAsync();
            var otherCompany = await companyRepository.Query().Where(x => x.Name == "My Company (Chicago)").FirstAsync();

            mainCompany.Succeed.Should().BeTrue(mainCompany.Message);
            otherCompany.Succeed.Should().BeTrue(otherCompany.Message);

            var inMainCompany = new OdooContext { AllowedCompanyId = mainCompany.Value.Id };
            var inOtherCompany = new OdooContext { AllowedCompanyId = otherCompany.Value.Id };
            var partner = OdooDictionaryModel.Create(() => new IntegrationPartnerOdooModel
            {
                Name = "Test Partner Of Chicago",
                CompanyId = otherCompany.Value.Id
            });

            var createdInWrongCompany = await partnerRepository.CreateAsync(partner, inMainCompany);

            createdInWrongCompany.Failed.Should().BeTrue("the company of the record is not allowed in context");

            var partnerId = await partnerRepository.CreateAsync(partner, inOtherCompany);

            partnerId.Succeed.Should().BeTrue(partnerId.Message);

            try
            {
                var seenFromMainCompany = await partnerRepository.Query().WithContext(inMainCompany).ById(partnerId.Value).FirstOrDefaultAsync();
                var seenFromOtherCompany = await partnerRepository.Query().WithContext(inOtherCompany).ById(partnerId.Value).FirstOrDefaultAsync();

                seenFromMainCompany.Succeed.Should().BeTrue(seenFromMainCompany.Message);
                seenFromOtherCompany.Succeed.Should().BeTrue(seenFromOtherCompany.Message);

                seenFromMainCompany.Value.Should().BeNull();
                seenFromOtherCompany.Value.CompanyId.Should().Be(otherCompany.Value.Id);
            }
            finally
            {
                await partnerRepository.DeleteAsync(partnerId.Value, inOtherCompany);
            }
        }
    }

    [OdooTable("res.company")]
    public class CompanyOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }
    }
}
