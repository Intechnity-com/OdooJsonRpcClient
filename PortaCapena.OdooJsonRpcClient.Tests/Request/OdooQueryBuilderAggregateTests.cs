using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Newtonsoft.Json;
using PortaCapena.OdooJsonRpcClient.Consts;
using PortaCapena.OdooJsonRpcClient.Shared.Models.Fake;
using PortaCapena.OdooJsonRpcClient.Tests.Infrastructure;
using Xunit;

namespace PortaCapena.OdooJsonRpcClient.Tests.Request
{
    public class OdooQueryBuilderAggregateTests
    {
        private readonly FakeOdooServer _server = new FakeOdooServer();

        private OdooRepository<TestPartnerOdooModel> CreateRepository(params object[] groups)
        {
            _server.OnObjectCall = r => FakeOdooServer.Result(groups);
            return new OdooRepository<TestPartnerOdooModel>(_server.CreateClient());
        }

        [Fact]
        public async Task Sum_sends_read_group_with_filters_and_returns_value()
        {
            var repository = CreateRepository(new { __count = 3, balance = 150.5 });

            var result = await repository.Query()
                .Where(x => x.IsCompany, OdooOperator.EqualsTo, true)
                .SumAsync(x => x.Balance);

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Should().Be(150.5m);
            var call = _server.ObjectCalls.Single();
            call.ModelMethod.Should().Be("read_group");
            call.ModelArgs.ToString(Formatting.None).Should().Be("[[[\"is_company\",\"=\",true]],[\"balance:sum\"],[]]");
            ((bool)call.Kwargs["lazy"]).Should().BeFalse();
        }

        [Theory]
        [InlineData("avg")]
        [InlineData("min")]
        [InlineData("max")]
        public async Task Other_aggregates_send_their_function(string function)
        {
            var repository = CreateRepository(new { __count = 2, credit_limit = 10.0 });
            var query = repository.Query();

            var result = function == "avg" ? await query.AverageAsync(x => x.CreditLimit)
                : function == "min" ? await query.MinAsync(x => x.CreditLimit)
                : await query.MaxAsync(x => x.CreditLimit);

            result.Value.Should().Be(10.0);
            _server.ObjectCalls.Single().ModelArgs[1].ToString(Formatting.None).Should().Be($"[\"credit_limit:{function}\"]");
        }

        [Fact]
        public async Task Sum_of_no_records_is_default()
        {
            var repository = CreateRepository(new { __count = 0, balance = false });

            var result = await repository.Query().SumAsync(x => x.Balance);

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Should().BeNull();
        }

        [Fact]
        public async Task Group_by_many2one_returns_id_as_key()
        {
            var repository = CreateRepository(
                new { __count = 2, country_id = new object[] { 20, "Poland" }, balance = 100.0 },
                new { __count = 1, country_id = false, balance = 5.0 });

            var result = await repository.Query().GroupBy(x => x.CountryId).SumAsync(x => x.Balance);

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Select(x => (x.Key, x.Count, x.Value)).Should().Equal((20L, 2L, 100m), (null, 1L, 5m));
            _server.ObjectCalls.Single().ModelArgs.ToString(Formatting.None).Should().Be("[[],[\"balance:sum\"],[\"country_id\"]]");
        }

        [Fact]
        public async Task Group_by_selection_returns_enum_key()
        {
            var repository = CreateRepository(new { __count = 4, type = "contact" }, new { __count = 1, type = "invoice" });

            var result = await repository.Query().GroupBy(x => x.Type).CountAsync();

            result.Value.Select(x => (x.Key, x.Value)).Should().Equal((TestPartnerTypeOdooEnum.Contact, 4L), (TestPartnerTypeOdooEnum.InvoiceAddress, 1L));
            _server.ObjectCalls.Single().ModelArgs.ToString(Formatting.None).Should().Be("[[],[\"type\"],[\"type\"]]");
        }

        [Fact]
        public async Task Failed_read_group_returns_failed_result()
        {
            _server.OnObjectCall = r => FakeOdooServer.Error("odoo.exceptions.AccessError", "no access");
            var repository = new OdooRepository<TestPartnerOdooModel>(_server.CreateClient());

            var sum = await repository.Query().SumAsync(x => x.Balance);
            var groups = await repository.Query().GroupBy(x => x.CountryId).CountAsync();

            sum.Failed.Should().BeTrue();
            groups.Failed.Should().BeTrue();
        }
    }
}
