using System.Threading.Tasks;
using FluentAssertions;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Shared;
using Xunit;

namespace OdooJsonRpcClient.Example.Api
{
    /// <summary>
    /// CRM lead from an external form (website, landing page) on Odoo 19 (docker/odoo19) with the JSON API.
    /// Common forum problem: <c>name</c> is required and many2one fields (<c>user_id</c>, <c>partner_id</c>) take ids.
    /// </summary>
    public class CrmLeadIntegrationTestsJsonApi : RequestTestBase
    {
        [Fact]
        public async Task Lead_can_be_created_and_won()
        {
            var leadRepository = new OdooRepository<LeadOdooModel>(JsonApiTestConfig);

            var lead = OdooDictionaryModel.Create(() => new LeadOdooModel
            {
                Name = "Website: price request",
                Type = "opportunity",
                ContactName = "Jan Kowalski",
                EmailFrom = "jan.kowalski@example.com",
                Phone = "+48 600 000 000",
                ExpectedRevenue = 1500
            });
            var leadId = await leadRepository.CreateAsync(lead);

            leadId.Succeed.Should().BeTrue(leadId.Message);

            try
            {
                var created = await leadRepository.Query().ById(leadId.Value).FirstAsync();

                created.Succeed.Should().BeTrue(created.Message);

                created.Value.ContactName.Should().Be("Jan Kowalski");
                created.Value.EmailFrom.Should().Be("jan.kowalski@example.com");
                created.Value.StageId.Should().NotBeNull("Odoo puts a new opportunity in the first stage");

                var won = await leadRepository.ActionAsync<object>("action_set_won", leadId.Value);

                won.Succeed.Should().BeTrue(won.Message);

                var wonLead = await leadRepository.Query().ById(leadId.Value).FirstAsync();

                wonLead.Succeed.Should().BeTrue(wonLead.Message);

                wonLead.Value.Probability.Should().Be(100);
                wonLead.Value.StageId.Should().NotBe(created.Value.StageId);
            }
            finally
            {
                await leadRepository.DeleteAsync(leadId.Value);
            }
        }

        [Fact]
        public async Task Lead_without_name_returns_failed_result()
        {
            var leadRepository = new OdooRepository<LeadOdooModel>(JsonApiTestConfig);

            var lead = OdooDictionaryModel.Create(() => new LeadOdooModel { EmailFrom = "no.name@example.com" });
            var leadId = await leadRepository.CreateAsync(lead);

            leadId.Failed.Should().BeTrue();
        }
    }

    [OdooTable("crm.lead")]
    public class LeadOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        /// <summary><c>lead</c> or <c>opportunity</c>.</summary>
        [OdooProperty("type")]
        public string Type { get; set; }

        [OdooProperty("contact_name")]
        public string ContactName { get; set; }

        [OdooProperty("email_from")]
        public string EmailFrom { get; set; }

        [OdooProperty("phone")]
        public string Phone { get; set; }

        [OdooProperty("expected_revenue")]
        public decimal? ExpectedRevenue { get; set; }

        [OdooProperty("stage_id")]
        public long? StageId { get; set; }

        [OdooProperty("probability")]
        public double? Probability { get; set; }
    }
}
