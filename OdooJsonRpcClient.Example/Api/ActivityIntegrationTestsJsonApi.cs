using System;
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
    /// Scheduled activity (mail.activity) on a record on Odoo 19 (docker/odoo19) with the JSON API.
    /// Common forum problem: <c>res_model_id</c> is the id of the model in <c>ir.model</c>, not the model name.
    /// </summary>
    public class ActivityIntegrationTestsJsonApi : RequestTestBase
    {
        [Fact]
        public async Task Activity_can_be_scheduled_and_marked_as_done()
        {
            var partnerRepository = new OdooRepository<IntegrationPartnerOdooModel>(JsonApiTestConfig);
            var modelRepository = new OdooRepository<ModelOdooModel>(JsonApiTestConfig);
            var modelDataRepository = new OdooRepository<IntegrationModelDataOdooModel>(JsonApiTestConfig);
            var activityRepository = new OdooRepository<ActivityOdooModel>(JsonApiTestConfig);

            var partnerModel = await modelRepository.Query().Where(x => x.Model == "res.partner").FirstAsync();
            var todoType = await modelDataRepository.Query().Where(x => x.Module == "mail" && x.Name == "mail_activity_data_todo").FirstAsync();

            partnerModel.Succeed.Should().BeTrue(partnerModel.Message);
            todoType.Succeed.Should().BeTrue(todoType.Message);

            var partner = OdooDictionaryModel.Create(() => new IntegrationPartnerOdooModel { Name = "Test Partner With Activity" });
            var partnerId = await partnerRepository.CreateAsync(partner);

            partnerId.Succeed.Should().BeTrue(partnerId.Message);

            try
            {
                var deadline = DateTime.Today.AddDays(7);
                var activity = OdooDictionaryModel.Create(() => new ActivityOdooModel
                {
                    ActivityTypeId = todoType.Value.ResId,
                    ResModelId = partnerModel.Value.Id,
                    ResId = partnerId.Value,
                    Summary = "Call the customer",
                    DateDeadline = deadline
                });
                var activityId = await activityRepository.CreateAsync(activity);

                activityId.Succeed.Should().BeTrue(activityId.Message);

                var scheduled = await activityRepository.Query().ById(activityId.Value).FirstAsync();

                scheduled.Succeed.Should().BeTrue(scheduled.Message);

                scheduled.Value.ResModel.Should().Be("res.partner");
                scheduled.Value.ResId.Should().Be(partnerId.Value);
                scheduled.Value.Summary.Should().Be("Call the customer");
                scheduled.Value.DateDeadline.Should().Be(deadline);
                scheduled.Value.State.Should().Be("planned");

                // done activity is removed and posted in the chatter of the record
                var done = await activityRepository.ActionAsync<object>("action_feedback", activityId.Value);

                done.Succeed.Should().BeTrue(done.Message);

                var afterDone = await activityRepository.Query().ById(activityId.Value).FirstOrDefaultAsync();

                afterDone.Succeed.Should().BeTrue(afterDone.Message);

                afterDone.Value.Should().BeNull();
            }
            finally
            {
                await partnerRepository.DeleteAsync(partnerId.Value);
            }
        }
    }

    [OdooTable("ir.model")]
    public class ModelOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("model")]
        public string Model { get; set; }
    }

    [OdooTable("mail.activity")]
    public class ActivityOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("activity_type_id")]
        public long? ActivityTypeId { get; set; }

        /// <summary>Id of the model in <c>ir.model</c>.</summary>
        [OdooProperty("res_model_id")]
        public long? ResModelId { get; set; }

        [OdooProperty("res_model")]
        public string ResModel { get; set; }

        [OdooProperty("res_id")]
        public long? ResId { get; set; }

        [OdooProperty("summary")]
        public string Summary { get; set; }

        [OdooProperty("date_deadline")]
        public DateTime? DateDeadline { get; set; }

        [OdooProperty("state")]
        public string State { get; set; }
    }
}
