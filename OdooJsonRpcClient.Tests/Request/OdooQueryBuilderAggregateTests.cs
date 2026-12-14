using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Newtonsoft.Json;
using OdooJsonRpcClient.Consts;
using OdooJsonRpcClient.Shared.Models.Fake;
using OdooJsonRpcClient.Tests.Infrastructure;
using Xunit;

namespace OdooJsonRpcClient.Tests.Request
{
    public class OdooQueryBuilderAggregateTests
    {
        private readonly FakeOdooServer _server = new FakeOdooServer();

        [Fact]
        public async Task Sum_sends_read_group_with_filters_and_returns_value()
        {
            _server.OnObjectCall = r => FakeOdooServer.Result(new object[]
            {
                new { __count = 3, balance = 150.5 }
            });
            var repository = new OdooRepository<TestPartnerOdooModel>(_server.CreateClient());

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
            _server.OnObjectCall = r => FakeOdooServer.Result(new object[]
            {
                new { __count = 2, credit_limit = 10.0 }
            });
            var repository = new OdooRepository<TestPartnerOdooModel>(_server.CreateClient());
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
            _server.OnObjectCall = r => FakeOdooServer.Result(new object[]
            {
                new { __count = 0, balance = false }
            });
            var repository = new OdooRepository<TestPartnerOdooModel>(_server.CreateClient());

            var result = await repository.Query().SumAsync(x => x.Balance);

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Should().BeNull();
        }

        [Fact]
        public async Task Group_by_many2one_returns_id_as_key()
        {
            _server.OnObjectCall = r => FakeOdooServer.Result(new object[]
            {
                new { __count = 2, country_id = new object[] { 20, "Poland" }, balance = 100.0 },
                new { __count = 1, country_id = false, balance = 5.0 }
            });
            var repository = new OdooRepository<TestPartnerOdooModel>(_server.CreateClient());

            var result = await repository.Query().GroupBy(x => x.CountryId).SumAsync(x => x.Balance);

            result.Succeed.Should().BeTrue(result.Message);
            result.Value.Select(x => (x.Key, x.Count, x.Value)).Should().Equal((20L, 2L, 100m), (null, 1L, 5m));
            _server.ObjectCalls.Single().ModelArgs.ToString(Formatting.None).Should().Be("[[],[\"balance:sum\"],[\"country_id\"]]");
        }

        [Theory]
        [InlineData("sum")]
        [InlineData("avg")]
        [InlineData("min")]
        [InlineData("max")]
        public async Task Group_aggregates_send_their_function(string function)
        {
            _server.OnObjectCall = r => FakeOdooServer.Result(new object[]
            {
                new { __count = 2, country_id = new object[] { 20, "Poland" }, credit_limit = 10.0 }
            });
            var repository = new OdooRepository<TestPartnerOdooModel>(_server.CreateClient());
            var groups = repository.Query().GroupBy(x => x.CountryId);

            var result = function == "sum" ? await groups.SumAsync(x => x.CreditLimit)
                : function == "avg" ? await groups.AverageAsync(x => x.CreditLimit)
                : function == "min" ? await groups.MinAsync(x => x.CreditLimit)
                : await groups.MaxAsync(x => x.CreditLimit);

            result.Value.Select(x => (x.Key, x.Count, x.Value)).Should().Equal((20L, 2L, 10.0));
            _server.ObjectCalls.Single().ModelArgs.ToString(Formatting.None).Should().Be($"[[],[\"credit_limit:{function}\"],[\"country_id\"]]");
        }

        [Fact]
        public async Task Group_by_selection_returns_enum_key()
        {
            _server.OnObjectCall = r => FakeOdooServer.Result(new object[]
            {
                new { __count = 4, type = "contact" },
                new { __count = 1, type = "invoice" }
            });
            var repository = new OdooRepository<TestPartnerOdooModel>(_server.CreateClient());

            var result = await repository.Query().GroupBy(x => x.Type).CountAsync();

            result.Value.Select(x => (x.Key, x.Value)).Should().Equal((TestPartnerTypeOdooEnum.Contact, 4L), (TestPartnerTypeOdooEnum.InvoiceAddress, 1L));
            _server.ObjectCalls.Single().ModelArgs.ToString(Formatting.None).Should().Be("[[],[\"type\"],[\"type\"]]");
        }

        [Fact]
        public async Task Group_by_date_sends_period_and_returns_label_key()
        {
            _server.OnObjectCall = r => FakeOdooServer.Result(new object[]
            {
                new Dictionary<string,
                object> { ["__count"] = 2, ["create_date:month"] = "November 2026" },
                new Dictionary<string,
                object> { ["__count"] = 1, ["create_date:month"] = false }
            });
            var repository = new OdooRepository<TestPartnerOdooModel>(_server.CreateClient());

            var result = await repository.Query().GroupBy(x => x.CreateDate, OdooDateGroup.Month).CountAsync();

            result.Value.Select(x => (x.Key, x.Value)).Should().Equal(("November 2026", 2L), (null, 1L));
            _server.ObjectCalls.Single().ModelArgs.ToString(Formatting.None).Should().Be("[[],[\"create_date\"],[\"create_date:month\"]]");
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
