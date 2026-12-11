using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Newtonsoft.Json;
using PortaCapena.OdooJsonRpcClient.Consts;
using PortaCapena.OdooJsonRpcClient.Request;
using PortaCapena.OdooJsonRpcClient.Shared.Models.Fake;
using PortaCapena.OdooJsonRpcClient.Tests.Infrastructure;
using Xunit;

namespace PortaCapena.OdooJsonRpcClient.Tests.Request
{
    public class OdooDeepWhereTests
    {
        [Fact]
        public void Where_through_navigation_sends_foreign_key_path()
        {
            var query = OdooQuery<TestOrderOdooModel>.Create()
                .Where(x => x.Partner.Name, OdooOperator.EqualsTo, "Azure")
                .Where(x => x.Partner.Country.Code, OdooOperator.EqualsTo, "PL");

            JsonConvert.SerializeObject(query.Filters).Should().Be("[[\"partner_id.name\",\"=\",\"Azure\"],[\"partner_id.country_id.code\",\"=\",\"PL\"]]");
        }

        [Fact]
        public void Where_on_navigation_property_uses_its_foreign_key()
        {
            var query = OdooQuery<TestOrderOdooModel>.Create().Where(x => x.Partner, OdooOperator.EqualsTo, 5);

            JsonConvert.SerializeObject(query.Filters).Should().Be("[[\"partner_id\",\"=\",5]]");
        }

        [Fact]
        public void Where_on_own_property_is_unchanged()
        {
            var query = OdooQuery<TestOrderOdooModel>.Create().Where(x => x.Name, OdooOperator.EqualsTo, "SO1");

            JsonConvert.SerializeObject(query.Filters).Should().Be("[[\"name\",\"=\",\"SO1\"]]");
        }

        [Fact]
        public void Filter_through_navigation_sends_foreign_key_path()
        {
            var filter = OdooFilter<TestOrderOdooModel>.Create()
                .EqualTo(x => x.Partner.Country.Code, "PL")
                .Or()
                .ILike(x => x.Partner.Name, "azure");

            JsonConvert.SerializeObject(filter).Should().Be("[[\"partner_id.country_id.code\",\"=\",\"PL\"],\"|\",[\"partner_id.name\",\"ilike\",\"azure\"]]");
        }

        [Fact]
        public void Where_through_property_without_include_throws()
        {
            Action act = () => OdooQuery<TestOrderLineOdooModel>.Create().Where(x => x.Name.Length, OdooOperator.EqualsTo, 1);

            act.Should().Throw<ArgumentException>().WithMessage("*String.Length*[OdooProperty]*");
        }

        [Fact]
        public async Task Query_builder_and_include_query_send_foreign_key_path()
        {
            var server = new FakeOdooServer();
            server.OnObjectCall = r => FakeOdooServer.Result(r.Model == "test.order"
                ? new object[] { new { id = 1, line_ids = new[] { 3 } } }
                : new object[] { new { id = 3 } });
            var repository = new OdooRepository<TestOrderOdooModel>(server.CreateClient());

            await repository.Query()
                .Where(x => x.Partner.Country.Code, OdooOperator.EqualsTo, "PL")
                .Include(x => x.Lines, q => q.Where(x => x.Country.Code, OdooOperator.EqualsTo, "DE"))
                .ToListAsync();

            var calls = server.ObjectCalls;
            JsonConvert.SerializeObject(calls.Single(x => x.Model == "test.order").ModelArgs).Should().Be("[[[\"partner_id.country_id.code\",\"=\",\"PL\"]]]");
            JsonConvert.SerializeObject(calls.Single(x => x.Model == "test.order.line").ModelArgs).Should().Be("[[[\"id\",\"in\",[3]],[\"country_id.code\",\"=\",\"DE\"]]]");
        }
    }
}
