using System.Threading.Tasks;
using FluentAssertions;
using OdooJsonRpcClient.Shared;
using OdooJsonRpcClient.Shared.Models;
using Xunit;

namespace OdooJsonRpcClient.Example.Api
{
    /// <summary>
    /// Model classes compared with Odoo models (<c>fields_get</c>) on Odoo 19 (docker/odoo19) with the JSON API.
    /// </summary>
    public class ModelValidationIntegrationTestsJsonApi : RequestTestBase
    {
        [Fact]
        public async Task Matching_models_have_no_problems()
        {
            var partners = await new OdooRepository<IntegrationPartnerOdooModel>(JsonApiTestConfig).ValidateModelAsync();
            var invoices = await new OdooRepository<IntegrationInvoiceOdooModel>(JsonApiTestConfig).ValidateModelAsync();

            partners.Succeed.Should().BeTrue(partners.Message);
            partners.Value.Should().BeEmpty();
            invoices.Succeed.Should().BeTrue(invoices.Message);
            invoices.Value.Should().BeEmpty();
        }
    }
}
