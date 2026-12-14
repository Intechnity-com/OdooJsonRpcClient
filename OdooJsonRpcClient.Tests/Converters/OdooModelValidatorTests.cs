using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Newtonsoft.Json;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Tests.Infrastructure;
using Xunit;

namespace OdooJsonRpcClient.Tests.Converters
{
    public class OdooModelValidatorTests
    {
        private readonly FakeOdooServer _server = new FakeOdooServer();

        [Fact]
        public async Task Model_matching_odoo_has_no_problems()
        {
            _server.OnObjectCall = r => FakeOdooServer.Result(new
            {
                id = new { type = "integer" },
                name = new { type = "char" },
                country_id = new { type = "many2one" },
                category_id = new { type = "many2many" },
                create_date = new { type = "datetime" },
                state = new { type = "selection", selection = new[] { new[] { "draft", "Draft" }, new[] { "done", "Done" } } },
            });
            var repository = new OdooRepository<TestValidatedOdooModel>(_server.CreateClient());

            var result = await repository.ValidateModelAsync();

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Should().BeEmpty();
            var call = _server.ObjectCalls.Single();
            call.Model.Should().Be("test.validated");
            call.ModelMethod.Should().Be("fields_get");
            call.Kwargs["attributes"].ToString(Formatting.None).Should().Be("[\"type\",\"selection\"]");
        }

        [Fact]
        public async Task Missing_field_wrong_type_and_missing_enum_value_are_reported()
        {
            _server.OnObjectCall = r => FakeOdooServer.Result(new
            {
                id = new { type = "integer" },
                name = new { type = "many2one" },
                country_id = new { type = "many2one" },
                create_date = new { type = "datetime" },
                state = new { type = "selection", selection = new[] { new[] { "draft", "Draft" } } },
            });
            var repository = new OdooRepository<TestValidatedOdooModel>(_server.CreateClient());

            var result = await repository.ValidateModelAsync();

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Should().BeEquivalentTo(
                "TestValidatedOdooModel.Name: type 'String' does not match Odoo type 'many2one' of 'name'.",
                "TestValidatedOdooModel.CategoryIds: field 'category_id' does not exist in 'test.validated'.",
                "TestValidatedOdooModel.State: value 'done' of enum 'TestValidatedStateOdooEnum' is not in selection of 'state'.");
        }

        [Fact]
        public async Task Unknown_model_returns_failed_result()
        {
            _server.OnObjectCall = r => FakeOdooServer.Error("builtins.KeyError", "test.validated");
            var repository = new OdooRepository<TestValidatedOdooModel>(_server.CreateClient());

            var result = await repository.ValidateModelAsync();

            result.Failed.Should().BeTrue();
        }
    }

    [OdooTable("test.validated")]
    public class TestValidatedOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("country_id")]
        public long? CountryId { get; set; }

        [OdooInclude(nameof(CountryId))]
        public TestValidatedOdooModel Country { get; set; }

        [OdooProperty("category_id")]
        public long[] CategoryIds { get; set; }

        [OdooProperty("create_date")]
        public DateTime? CreateDate { get; set; }

        [OdooProperty("state")]
        public TestValidatedStateOdooEnum? State { get; set; }

        [OdooIgnore]
        public string Computed { get; set; }
    }

    public enum TestValidatedStateOdooEnum
    {
        [OdooEnum("draft")]
        Draft = 1,

        [OdooEnum("done")]
        Done = 2,
    }
}
