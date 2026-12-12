using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OdooJsonRpcClient.Shared.Models.Fake;
using OdooJsonRpcClient.Tests.Infrastructure;
using Xunit;

namespace OdooJsonRpcClient.Tests.Request
{
    public class OdooWebSearchReadTests
    {
        private readonly FakeOdooServer _server = new FakeOdooServer();

        private OdooRepository<TestOrderOdooModel> CreateRepository(int major, object webSearchReadResult)
        {
            _server.OnVersion = r => FakeOdooServer.Result(new { server_version = $"{major}.0", server_serie = $"{major}.0", protocol_version = 1, server_version_info = new object[] { major, 0, 0, "final", 0, "" } });
            _server.OnObjectCall = r => r.ModelMethod == "web_search_read"
                ? FakeOdooServer.Result(webSearchReadResult)
                : FakeOdooServer.Result(new object[0]);
            return new OdooRepository<TestOrderOdooModel>(_server.CreateClient());
        }

        [Fact]
        public async Task Odoo_17_reads_includes_in_one_request()
        {
            var repository = CreateRepository(17, new
            {
                length = 1,
                records = new[]
                {
                    new
                    {
                        id = 1,
                        partner_id = new { id = 7, name = "Partner", country_id = new { id = 20, code = "PL" } },
                        line_ids = new object[] { new { id = 3, name = "B" }, new { id = 2, name = "A" }, new { id = 4 } },
                        tag_ids = new object[0],
                    }
                }
            });

            var result = await repository.Query()
                .Where(x => x.Id > 0)
                .Include(x => x.Partner).ThenInclude(x => x.Country)
                .Include(x => x.Lines, q => q.OrderBy(l => l.Name).Take(2))
                .ToListAsync();

            result.Succeed.Should().BeTrue(result.Message);
            var order = result.Value.Single();
            order.PartnerId.Should().Be(7);
            order.Partner.Name.Should().Be("Partner");
            order.Partner.CountryId.Should().Be(20);
            order.Partner.Country.Code.Should().Be("PL");
            order.LineIds.Should().Equal(3, 2, 4);
            order.Lines.Select(x => x.Name).Should().Equal("B", "A");

            var call = _server.ObjectCalls.Single();
            call.ModelMethod.Should().Be("web_search_read");
            call.Kwargs["domain"].ToString(Formatting.None).Should().Be("[[\"id\",\">\",0]]");
            var specification = (JObject)call.Kwargs["specification"];
            specification["partner_id"]["fields"]["country_id"]["fields"]["code"].Should().NotBeNull();
            specification["line_ids"]["order"].Value<string>().Should().Be("name ASC");
            specification["line_ids"]["limit"].Value<int>().Should().Be(2);
            specification["id"].Should().NotBeNull();
        }

        [Fact]
        public async Task Empty_many2one_and_collection_give_null_and_empty()
        {
            var repository = CreateRepository(19, new { length = 1, records = new[] { new { id = 1, partner_id = false, line_ids = new object[0] } } });

            var result = await repository.Query().Include(x => x.Partner).Include(x => x.Lines).ToListAsync();

            var order = result.Value.Single();
            order.PartnerId.Should().BeNull();
            order.Partner.Should().BeNull();
            order.Lines.Should().BeEmpty();
        }

        [Theory]
        [InlineData(16, false)]
        [InlineData(17, true)]
        public async Task Version_decides_about_web_search_read(int major, bool expected)
        {
            var repository = CreateRepository(major, new { length = 0, records = new object[0] });

            await repository.Query().Include(x => x.Partner).ToListAsync();

            _server.ObjectCalls.Any(x => x.ModelMethod == "web_search_read").Should().Be(expected);
        }

        [Fact]
        public async Task Include_with_filter_or_skip_uses_separate_requests()
        {
            var repository = CreateRepository(17, new { length = 0, records = new object[0] });

            await repository.Query().Include(x => x.Lines, q => q.Where(l => l.Name == "A")).ToListAsync();
            await repository.Query().Include(x => x.Lines, q => q.Skip(1)).ToListAsync();
            await repository.Query().Include(x => x.Partner, selectSimplifiedModel: false).ToListAsync();

            _server.ObjectCalls.Should().OnlyContain(x => x.ModelMethod == "search_read");
        }

        [Fact]
        public async Task Query_without_includes_uses_search_read()
        {
            var repository = CreateRepository(17, new { length = 0, records = new object[0] });

            await repository.Query().ToListAsync();

            _server.ObjectCalls.Single().ModelMethod.Should().Be("search_read");
        }

        [Fact]
        public async Task Saas_version_is_recognized()
        {
            var repository = CreateRepository(17, new { length = 0, records = new object[0] });
            _server.OnVersion = r => FakeOdooServer.Result(new { server_version = "saas~17.2", server_serie = "saas~17.2", protocol_version = 1, server_version_info = new object[] { "saas~17", 2, 0, "final", 0, "" } });

            await repository.Query().Include(x => x.Partner).ToListAsync();

            _server.ObjectCalls.Single().ModelMethod.Should().Be("web_search_read");
        }
    }
}
