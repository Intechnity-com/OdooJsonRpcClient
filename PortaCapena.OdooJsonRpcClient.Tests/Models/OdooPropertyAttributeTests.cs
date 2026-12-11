using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PortaCapena.OdooJsonRpcClient.Consts;
using PortaCapena.OdooJsonRpcClient.Models;
using PortaCapena.OdooJsonRpcClient.Shared.Models.Fake;
using PortaCapena.OdooJsonRpcClient.Tests.Infrastructure;
using Xunit;

namespace PortaCapena.OdooJsonRpcClient.Tests.Models
{
    /// <summary>
    /// Models with [OdooProperty] / [OdooIgnore] only - no Newtonsoft attributes.
    /// </summary>
    public class OdooPropertyAttributeTests
    {
        private readonly FakeOdooServer _server = new FakeOdooServer();

        private static readonly object ProductRecord = new
        {
            id = 1,
            name = "Desk",
            type = "service",
            partner_id = new object[] { 5, "Partner" },
            tag_ids = new[] { 7, 8 },
            create_date = "2024-01-02 03:04:05",
            Note = "not an odoo field"
        };

        [Fact]
        public async Task Model_is_read_without_json_converter()
        {
            _server.OnObjectCall = r => FakeOdooServer.Result(new[] { ProductRecord });
            var repository = new OdooRepository<TestProductOdooModel>(_server.CreateClient());

            var result = await repository.Query().ToListAsync();

            result.Succeed.Should().BeTrue(result.Message);
            var product = result.Value.Single();
            product.Id.Should().Be(1);
            product.Name.Should().Be("Desk");
            product.Type.Should().Be(TestProductTypeOdooEnum.Service);
            product.PartnerId.Should().Be(5);
            product.TagIds.Should().Equal(7, 8);
            product.CreateDate.Should().Be(new DateTime(2024, 1, 2, 3, 4, 5));
            product.Note.Should().BeNull();
        }

        [Fact]
        public async Task False_many2one_is_read_as_null()
        {
            _server.OnObjectCall = r => FakeOdooServer.Result(new[] { new { id = 1, partner_id = false, type = false } });
            var repository = new OdooRepository<TestProductOdooModel>(_server.CreateClient());

            var result = await repository.Query().ToListAsync();

            result.Value.Single().PartnerId.Should().BeNull();
            result.Value.Single().Type.Should().BeNull();
        }

        [Fact]
        public async Task Query_uses_odoo_field_names()
        {
            var repository = new OdooRepository<TestProductOdooModel>(_server.CreateClient());

            await repository.Query()
                .Where(x => x.PartnerId, OdooOperator.EqualsTo, 5)
                .OrderBy(x => x.CreateDate)
                .Select(x => new { x.Name, x.Note })
                .ToListAsync();

            var call = _server.ObjectCalls.Single();
            JsonConvert.SerializeObject(call.ModelArgs).Should().Be("[[[\"partner_id\",\"=\",5]]]");
            call.Kwargs["order"].Value<string>().Should().Be("create_date ASC");
            call.Kwargs["fields"].ToObject<string[]>().Should().Equal("name");
        }

        [Fact]
        public async Task Simplified_model_skips_ignored_and_include_properties()
        {
            var repository = new OdooRepository<TestProductOdooModel>(_server.CreateClient());

            await repository.Query().SelectSimplifiedModel().ToListAsync();

            _server.ObjectCalls.Single().Kwargs["fields"].ToObject<string[]>().Should()
                .BeEquivalentTo("id", "name", "type", "partner_id", "tag_ids", "create_date");
        }

        [Fact]
        public async Task Create_model_is_sent_with_odoo_names_and_selection_keys()
        {
            _server.OnObjectCall = r => FakeOdooServer.Result(42);
            var client = _server.CreateClient();

            var result = await client.CreateAsync(new TestProductCreateModel { Name = "Desk", Type = TestProductTypeOdooEnum.Goods, PartnerId = 5, Note = "x" });

            result.Value.Should().Be(42);
            _server.ObjectCalls.Single().ModelArgs.ToString(Formatting.None).Should().Be("[{\"name\":\"Desk\",\"type\":\"consu\",\"partner_id\":5}]");
        }

        [Fact]
        public async Task Dictionary_model_uses_odoo_names_and_selection_keys()
        {
            _server.OnObjectCall = r => FakeOdooServer.Result(42);
            var client = _server.CreateClient();
            var model = OdooDictionaryModel.Create(() => new TestProductCreateModel { Name = "Desk", Type = TestProductTypeOdooEnum.Service });

            await client.CreateAsync(model);

            var call = _server.ObjectCalls.Single();
            call.Model.Should().Be("test.product");
            call.ModelArgs.ToString(Formatting.None).Should().Be("[{\"name\":\"Desk\",\"type\":\"service\"}]");
        }

        [Fact]
        public async Task Include_uses_odoo_property_foreign_key()
        {
            _server.OnObjectCall = r => r.Model == "test.product"
                ? FakeOdooServer.Result(new[] { ProductRecord })
                : FakeOdooServer.Result(new[] { new { id = 5, name = "Partner" } });
            var repository = new OdooRepository<TestProductOdooModel>(_server.CreateClient());

            var result = await repository.Query().Include(x => x.Partner).ToListAsync();

            result.Value.Single().Partner.Name.Should().Be("Partner");
            JsonConvert.SerializeObject(_server.ObjectCalls.Last().ModelArgs).Should().Be("[[[\"id\",\"in\",[5]]]]");
        }

        [Fact]
        public async Task Model_is_read_without_json_converter_with_json_api()
        {
            var server = new FakeOdooJsonApiServer { OnModelCall = r => FakeOdooJsonApiServer.Value(new[] { ProductRecord }) };
            var repository = new OdooRepository<TestProductOdooModel>(server.CreateClient());

            var result = await repository.Query().ToListAsync();

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Single().PartnerId.Should().Be(5);
            result.Value.Single().Type.Should().Be(TestProductTypeOdooEnum.Service);
        }

        [Fact]
        public async Task Create_model_is_sent_with_odoo_names_with_json_api()
        {
            var server = new FakeOdooJsonApiServer { OnModelCall = r => FakeOdooJsonApiServer.Value(new[] { 42 }) };
            var client = server.CreateClient();

            await client.CreateAsync(new TestProductCreateModel { Name = "Desk", Type = TestProductTypeOdooEnum.Goods, Note = "x" });

            server.ModelCalls.Single().Body["vals_list"].ToString(Formatting.None).Should().Be("[{\"name\":\"Desk\",\"type\":\"consu\",\"partner_id\":null}]");
        }

        [Fact]
        public async Task Ignore_null_skips_only_null_value()
        {
            _server.OnObjectCall = r => FakeOdooServer.Result(42);
            var client = _server.CreateClient();

            await client.CreateAsync(new TestProductCreateModel { Name = "Desk", Type = TestProductTypeOdooEnum.Goods, PartnerId = 5 });
            await client.CreateAsync(new TestProductCreateModel { Name = "Desk", Type = TestProductTypeOdooEnum.Goods, PartnerId = 5, Description = "Oak" });

            _server.ObjectCalls.Select(x => x.ModelArgs.ToString(Formatting.None)).Should().Equal(
                "[{\"name\":\"Desk\",\"type\":\"consu\",\"partner_id\":5}]",
                "[{\"name\":\"Desk\",\"type\":\"consu\",\"partner_id\":5,\"description\":\"Oak\"}]");
        }

        [Fact]
        public async Task Ignore_null_skips_null_value_with_json_api()
        {
            var server = new FakeOdooJsonApiServer { OnModelCall = r => FakeOdooJsonApiServer.Value(new[] { 42 }) };
            var client = server.CreateClient();

            await client.UpdateAsync(new TestProductCreateModel { Name = "Desk", Type = TestProductTypeOdooEnum.Goods, PartnerId = 5 }, 7);

            server.ModelCalls.Single().Body["vals"].ToString(Formatting.None).Should().Be("{\"name\":\"Desk\",\"type\":\"consu\",\"partner_id\":5}");
        }
    }
}
