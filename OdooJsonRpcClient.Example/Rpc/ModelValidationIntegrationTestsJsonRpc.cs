using System.Threading.Tasks;
using FluentAssertions;
using OdooJsonRpcClient.Shared;
using OdooJsonRpcClient.Shared.Models;
using Xunit;

namespace OdooJsonRpcClient.Example.Rpc
{
    /// <summary>
    /// Model classes compared with Odoo models (<c>fields_get</c>) on Odoo 15 (docker/odoo15) with JSON-RPC.
    /// </summary>
    public class ModelValidationIntegrationTestsJsonRpc : RequestTestBase
    {
        [Fact]
        public async Task Matching_model_has_no_problems()
        {
            var repository = new OdooRepository<IntegrationPartnerOdooModel>(TestConfig);

            var problems = await repository.ValidateModelAsync();

            problems.Succeed.Should().BeTrue(problems.Message);
            problems.Value.Should().BeEmpty();
        }

        [Fact]
        public async Task Field_of_newer_odoo_version_is_reported()
        {
            var repository = new OdooRepository<IntegrationInvoiceOdooModel>(TestConfig);

            var problems = await repository.ValidateModelAsync();

            problems.Succeed.Should().BeTrue(problems.Message);
            problems.Value.Should().Equal("IntegrationInvoiceOdooModel.InvoicePdfReportFile: field 'invoice_pdf_report_file' does not exist in 'account.move'.");
        }
    }
}
