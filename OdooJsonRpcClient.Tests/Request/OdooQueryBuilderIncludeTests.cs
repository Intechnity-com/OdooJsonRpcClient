using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Consts;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Shared.Models.Fake;
using OdooJsonRpcClient.Tests.Infrastructure;
using Xunit;

namespace OdooJsonRpcClient.Tests.Request
{
    public class OdooQueryBuilderIncludeTests
    {
        private readonly FakeOdooServer _server = new FakeOdooServer();
        private readonly Dictionary<string, object[]> _records = new Dictionary<string, object[]>();

        private OdooRepository<TestOrderOdooModel> CreateRepository()
        {
            _server.OnObjectCall = r =>
            {
                var records = _records.TryGetValue(r.Model, out var value) ? value : new object[0];
                var firstTerm = r.ModelArgs?[0]?.FirstOrDefault() as JArray;
                if (firstTerm == null || firstTerm[0].Value<string>() != "id" || firstTerm[1].Value<string>() != "in")
                    return FakeOdooServer.Result(records);

                // like Odoo: only requested ids, in database order (not in order of requested ids); other filters are not applied
                var ids = firstTerm[2].ToObject<long[]>();
                return FakeOdooServer.Result(records.Where(x => ids.Contains(JObject.FromObject(x)["id"].Value<long>())).ToArray());
            };
            return new OdooRepository<TestOrderOdooModel>(_server.CreateClient());
        }

        private IEnumerable<RecordedRequest> Reads(string model) => _server.ObjectCalls.Where(x => x.Model == model);

        [Fact]
        public async Task Include_reference_reads_related_records_of_all_records_in_one_call()
        {
            _records["test.order"] = new object[]
            {
                new { id = 1, partner_id = new object[] { 5, "A" } },
                new { id = 2, partner_id = new object[] { 6, "B" } },
                new { id = 3, partner_id = new object[] { 5, "A" } },
                new { id = 4, partner_id = false }
            };
            _records["test.partner"] = new object[] { new { id = 5, name = "A" }, new { id = 6, name = "B" } };
            var repository = CreateRepository();

            var result = await repository.Query().Include(x => x.Partner).ToListAsync();

            result.Succeed.Should().BeTrue();
            result.Value.Select(x => x.Partner?.Name).Should().Equal("A", "B", "A", null);
            result.Value[0].Partner.Should().BeSameAs(result.Value[2].Partner);
            var call = Reads("test.partner").Single();
            call.ModelMethod.Should().Be("search_read");
            JsonConvert.SerializeObject(call.ModelArgs).Should().Be("[[[\"id\",\"in\",[5,6]]]]");
        }

        [Fact]
        public async Task Include_works_with_record_model()
        {
            _records["test.order"] = new object[] { new { id = 1, name = "SO1", partner_id = new object[] { 5, "A" } } };
            _records["test.partner"] = new object[] { new { id = 5, name = "A" } };
            CreateRepository();
            var repository = new OdooRepository<TestOrderRecordOdooModel>(_server.CreateClient());

            var result = await repository.Query().Include(x => x.Partner).ToListAsync();

            result.Succeed.Should().BeTrue(result.Message);
            var order = result.Value.Single();
            order.Name.Should().Be("SO1");
            order.PartnerId.Should().Be(5);
            order.Partner.Name.Should().Be("A");
        }

        [Fact]
        public async Task Include_reads_fields_of_related_model_class()
        {
            _records["test.order"] = new object[] { new { id = 1, line_ids = new[] { 3 } } };
            _records["test.order.line"] = new object[] { new { id = 3, name = "line" } };
            var repository = CreateRepository();

            await repository.Query().Include(x => x.Lines).ToListAsync();

            Reads("test.order.line").Single().Kwargs["fields"].ToObject<string[]>().Should().BeEquivalentTo("id", "name", "country_id", "tag_ids");
        }

        [Fact]
        public async Task Include_without_simplified_model_reads_all_fields()
        {
            _records["test.order"] = new object[] { new { id = 1, line_ids = new[] { 3 } } };
            _records["test.order.line"] = new object[] { new { id = 3, name = "line" } };
            var repository = CreateRepository();

            await repository.Query().Include(x => x.Lines, selectSimplifiedModel: false).ToListAsync();

            (Reads("test.order.line").Single().Kwargs?["fields"]).Should().BeNull();
        }

        [Fact]
        public async Task Include_reads_archived_records_with_config_context()
        {
            _records["test.order"] = new object[] { new { id = 1, partner_id = new object[] { 5, "A" } } };
            _records["test.partner"] = new object[] { new { id = 5, name = "A" } };
            CreateRepository();
            var repository = new OdooRepository<TestOrderOdooModel>(_server.CreateClient(context: new OdooContext("pl_PL")));

            await repository.Query().Include(x => x.Partner).ToListAsync();

            var context = Reads("test.partner").Single().Kwargs["context"];
            context["active_test"].Value<bool>().Should().BeFalse();
            context["lang"].Value<string>().Should().Be("pl_PL");
            (Reads("test.order").Single().Kwargs?["context"]?["active_test"]).Should().BeNull("main query keeps Odoo default");
        }

        [Fact]
        public async Task Include_skips_related_records_without_access()
        {
            _records["test.order"] = new object[] { new { id = 1, partner_id = new object[] { 5, "A" } }, new { id = 2, partner_id = new object[] { 6, "B" } } };
            // search_read returns only records allowed by record rules
            _records["test.partner"] = new object[] { new { id = 6, name = "B" } };
            var repository = CreateRepository();

            var result = await repository.Query().Include(x => x.Partner).ToListAsync();

            result.Succeed.Should().BeTrue();
            result.Value.Select(x => x.Partner?.Name).Should().Equal(null, "B");
        }

        [Fact]
        public async Task Include_collection_keeps_order_of_foreign_key_ids()
        {
            _records["test.order"] = new object[] { new { id = 1, line_ids = new[] { 3, 1 } }, new { id = 2, line_ids = new int[0] } };
            _records["test.order.line"] = new object[] { new { id = 1, name = "first" }, new { id = 3, name = "third" } };
            var repository = CreateRepository();

            var result = await repository.Query().Include(x => x.Lines).ToListAsync();

            result.Value[0].Lines.Select(x => x.Name).Should().Equal("third", "first");
            result.Value[1].Lines.Should().BeEmpty();
        }

        [Fact]
        public async Task Include_collection_sets_list_navigation_property()
        {
            _records["test.order"] = new object[] { new { id = 1, tag_ids = new[] { 8 } } };
            _records["test.country"] = new object[] { new { id = 8, code = "PL" } };
            var repository = CreateRepository();

            var result = await repository.Query().Include(x => x.Tags).ToListAsync();

            result.Value.Single().Tags.Should().BeOfType<List<TestCountryOdooModel>>()
                .Which.Single().Code.Should().Be("PL");
        }

        [Fact]
        public async Task ThenInclude_loads_related_records_of_included_records()
        {
            _records["test.order"] = new object[] { new { id = 1, line_ids = new[] { 3, 4 } } };
            _records["test.order.line"] = new object[] { new { id = 3, country_id = new object[] { 8, "PL" } }, new { id = 4, country_id = new object[] { 9, "DE" } } };
            _records["test.country"] = new object[] { new { id = 8, code = "PL" }, new { id = 9, code = "DE" } };
            var repository = CreateRepository();

            var result = await repository.Query().Include(x => x.Lines).ThenInclude(x => x.Country).ToListAsync();

            result.Value.Single().Lines.Select(x => x.Country.Code).Should().Equal("PL", "DE");
            Reads("test.country").Should().ContainSingle();
        }

        [Fact]
        public async Task Same_include_used_twice_is_read_once()
        {
            _records["test.order"] = new object[] { new { id = 1, partner_id = new object[] { 5, "A" }, line_ids = new[] { 3 } } };
            _records["test.order.line"] = new object[] { new { id = 3, country_id = new object[] { 8, "PL" } } };
            _records["test.country"] = new object[] { new { id = 8, code = "PL" } };
            _records["test.partner"] = new object[] { new { id = 5, name = "A" } };
            var repository = CreateRepository();

            var result = await repository.Query()
                .Include(x => x.Lines).ThenInclude(x => x.Country)
                .Include(x => x.Partner)
                .Include(x => x.Lines)
                .ToListAsync();

            Reads("test.order.line").Should().ContainSingle();
            result.Value.Single().Lines.Single().Country.Code.Should().Be("PL");
            result.Value.Single().Partner.Name.Should().Be("A");
        }

        [Fact]
        public async Task Same_include_with_different_ThenIncludes_is_read_once()
        {
            _records["test.order"] = new object[] { new { id = 1, line_ids = new[] { 3 } } };
            _records["test.order.line"] = new object[] { new { id = 3, country_id = new object[] { 8, "PL" }, tag_ids = new[] { 9 } } };
            _records["test.country"] = new object[] { new { id = 8, code = "PL" }, new { id = 9, code = "DE" } };
            var repository = CreateRepository();

            var result = await repository.Query()
                .Include(x => x.Lines).ThenInclude(x => x.Country)
                .Include(x => x.Lines).ThenInclude(x => x.Tags)
                .ToListAsync();

            Reads("test.order.line").Should().ContainSingle();
            var line = result.Value.Single().Lines.Single();
            line.Country.Code.Should().Be("PL");
            line.Tags.Select(x => x.Code).Should().Equal("DE");
        }

        [Fact]
        public async Task Includes_of_one_level_are_read_in_parallel()
        {
            _records["test.order"] = new object[] { new { id = 1, partner_id = new object[] { 5, "A" }, line_ids = new[] { 3 } } };
            _records["test.order.line"] = new object[] { new { id = 3 } };
            _records["test.partner"] = new object[] { new { id = 5, name = "A" } };
            var repository = CreateRepository();
            var read = _server.OnObjectCall;
            _server.Delay = TimeSpan.FromMilliseconds(10); // like real http - request does not block the caller
            var bothStarted = new CountdownEvent(2);
            var parallel = true;
            _server.OnObjectCall = r =>
            {
                if (r.Model == "test.partner" || r.Model == "test.order.line")
                {
                    bothStarted.Signal();
                    parallel &= bothStarted.Wait(TimeSpan.FromSeconds(5));
                }
                return read(r);
            };

            var result = await repository.Query().Include(x => x.Partner).Include(x => x.Lines).ToListAsync();

            parallel.Should().BeTrue("second include must start before the first one is answered");
            result.Value.Single().Partner.Name.Should().Be("A");
            result.Value.Single().Lines.Should().ContainSingle();
        }

        [Fact]
        public async Task ThenInclude_does_not_wait_for_other_includes_of_parent_level()
        {
            _records["test.order"] = new object[] { new { id = 1, partner_id = new object[] { 5, "A" }, line_ids = new[] { 3 } } };
            _records["test.order.line"] = new object[] { new { id = 3, country_id = new object[] { 8, "PL" } } };
            _records["test.country"] = new object[] { new { id = 8, code = "PL" } };
            _records["test.partner"] = new object[] { new { id = 5, name = "A" } };
            var repository = CreateRepository();
            var read = _server.OnObjectCall;
            _server.Delay = TimeSpan.FromMilliseconds(10); // like real http - request does not block the caller
            var countryRead = new ManualResetEventSlim();
            var partnerWaited = false;
            _server.OnObjectCall = r =>
            {
                if (r.Model == "test.country")
                    countryRead.Set();
                if (r.Model == "test.partner")
                    partnerWaited = countryRead.Wait(TimeSpan.FromSeconds(5));
                return read(r);
            };

            var result = await repository.Query().Include(x => x.Partner).Include(x => x.Lines).ThenInclude(x => x.Country).ToListAsync();

            partnerWaited.Should().BeTrue("ThenInclude must start while the partner include is still running");
            result.Value.Single().Lines.Single().Country.Code.Should().Be("PL");
            result.Value.Single().Partner.Name.Should().Be("A");
        }

        [Fact]
        public async Task Include_does_not_read_when_no_foreign_key_is_set()
        {
            _records["test.order"] = new object[] { new { id = 1, partner_id = false } };
            var repository = CreateRepository();

            var result = await repository.Query().Include(x => x.Partner).ToListAsync();

            result.Value.Single().Partner.Should().BeNull();
            Reads("test.partner").Should().BeEmpty();
        }

        [Fact]
        public async Task Include_with_select_also_requests_foreign_key_field()
        {
            _records["test.order"] = new object[0];
            var repository = CreateRepository();
            var query = repository.Query().Select(x => new { x.Name }).Include(x => x.Partner);

            await query.ToListAsync();
            await query.ToListAsync();

            _server.ObjectCalls.Select(x => x.Kwargs["fields"].ToObject<string[]>()).Should()
                .AllSatisfy(fields => fields.Should().BeEquivalentTo("name", "partner_id"));
        }

        [Fact]
        public async Task Include_uses_query_context()
        {
            _records["test.order"] = new object[] { new { id = 1, partner_id = new object[] { 5, "A" } } };
            _records["test.partner"] = new object[] { new { id = 5, name = "A" } };
            var repository = CreateRepository();

            await repository.Query().Include(x => x.Partner).WithContext("lang", "pl_PL").ToListAsync();

            ((string)Reads("test.partner").Single().Kwargs["context"]["lang"]).Should().Be("pl_PL");
        }

        [Fact]
        public async Task Failed_include_read_returns_failed_result()
        {
            _records["test.order"] = new object[] { new { id = 1, partner_id = new object[] { 5, "A" } } };
            var repository = CreateRepository();
            var onObjectCall = _server.OnObjectCall;
            _server.OnObjectCall = r => r.Model == "test.partner" ? FakeOdooServer.Error("odoo.exceptions.AccessError", "no access") : onObjectCall(r);

            var result = await repository.Query().Include(x => x.Partner).ToListAsync();

            result.Failed.Should().BeTrue();
            result.Error.Data.Message.Should().Be("no access");
        }

        [Fact]
        public async Task FirstOrDefault_loads_includes_and_Any_does_not()
        {
            _records["test.order"] = new object[] { new { id = 1, partner_id = new object[] { 5, "A" } } };
            _records["test.partner"] = new object[] { new { id = 5, name = "A" } };
            var repository = CreateRepository();
            var query = repository.Query().Include(x => x.Partner);

            var any = await query.AnyAsync();
            Reads("test.partner").Should().BeEmpty();

            var first = await query.FirstOrDefaultAsync();

            any.Value.Should().BeTrue();
            first.Value.Partner.Name.Should().Be("A");
            Reads("test.partner").Should().ContainSingle();
        }

        [Fact]
        public async Task Filtered_include_sends_ids_filters_and_order_to_odoo_without_limit()
        {
            _records["test.order"] = new object[] { new { id = 1, line_ids = new[] { 3, 4 } }, new { id = 2, line_ids = new[] { 5 } } };
            var repository = CreateRepository();

            await repository.Query()
                .Include(x => x.Lines, q => q.Where(x => x.Name, OdooOperator.NotEqualsTo, "x").OrderByDescending(x => x.Id).Skip(1).Take(2))
                .ToListAsync();

            var call = _server.ObjectCalls.Single(x => x.Model == "test.order.line");
            call.ModelMethod.Should().Be("search_read");
            JsonConvert.SerializeObject(call.ModelArgs).Should().Be("[[[\"id\",\"in\",[3,4,5]],[\"name\",\"!=\",\"x\"]]]");
            call.Kwargs["order"].Value<string>().Should().Be("id DESC");
            call.Kwargs["fields"].ToObject<string[]>().Should().BeEquivalentTo("id", "name", "country_id", "tag_ids");
            call.Kwargs["limit"].Should().BeNull();
            call.Kwargs["offset"].Should().BeNull();
        }

        [Fact]
        public async Task Filtered_include_skips_and_takes_in_query_order_for_every_record()
        {
            _records["test.order"] = new object[] { new { id = 1, line_ids = new[] { 1, 2, 3 } }, new { id = 2, line_ids = new[] { 4, 5 } } };
            // search_read result in query order (id DESC), line 6 filtered out by Odoo
            _records["test.order.line"] = new object[] { new { id = 5 }, new { id = 4 }, new { id = 3 }, new { id = 2 }, new { id = 1 } };
            var repository = CreateRepository();

            var result = await repository.Query()
                .Include(x => x.Lines, q => q.OrderByDescending(x => x.Id).Skip(1).Take(1))
                .ToListAsync();

            result.Value[0].Lines.Select(x => x.Id).Should().Equal(2);
            result.Value[1].Lines.Select(x => x.Id).Should().Equal(4);
            result.Value[0].LineIds.Should().Equal(1, 2, 3);
        }

        [Fact]
        public async Task Filtered_include_without_order_keeps_odoo_order_and_takes_for_every_record()
        {
            _records["test.order"] = new object[] { new { id = 1, line_ids = new[] { 1, 2, 3 } }, new { id = 2, line_ids = new[] { 4, 5 } } };
            _records["test.order.line"] = new object[] { new { id = 1 }, new { id = 3 }, new { id = 4 }, new { id = 5 } };
            var repository = CreateRepository();

            var result = await repository.Query().Include(x => x.Lines, q => q.Take(5)).ToListAsync();

            result.Value[0].Lines.Select(x => x.Id).Should().Equal(1, 3);
            result.Value[1].Lines.Select(x => x.Id).Should().Equal(4, 5);
        }

        [Fact]
        public async Task Filtered_include_with_select_also_requests_foreign_keys_of_nested_includes()
        {
            _records["test.order"] = new object[] { new { id = 1, line_ids = new[] { 3 } } };
            _records["test.order.line"] = new object[] { new { id = 3, name = "line", country_id = new object[] { 8, "PL" } } };
            _records["test.country"] = new object[] { new { id = 8, code = "PL" } };
            var repository = CreateRepository();

            var result = await repository.Query()
                .Include(x => x.Lines, q => q.Select(x => new { x.Name })).ThenInclude(x => x.Country)
                .ToListAsync();

            _server.ObjectCalls.Single(x => x.Model == "test.order.line").Kwargs["fields"].ToObject<string[]>().Should().BeEquivalentTo("name", "country_id");
            result.Value.Single().Lines.Single().Country.Code.Should().Be("PL");
        }

        [Fact]
        public async Task Filtered_include_can_be_repeated_without_query_for_more_nested_includes()
        {
            _records["test.order"] = new object[] { new { id = 1, line_ids = new[] { 3, 4 } } };
            _records["test.order.line"] = new object[] { new { id = 3, country_id = new object[] { 8, "PL" } }, new { id = 4, country_id = new object[] { 8, "PL" } } };
            _records["test.country"] = new object[] { new { id = 8, code = "PL" } };
            var repository = CreateRepository();

            var result = await repository.Query()
                .Include(x => x.Lines, q => q.Take(1))
                .Include(x => x.Lines).ThenInclude(x => x.Country)
                .ToListAsync();

            result.Value.Single().Lines.Single().Country.Code.Should().Be("PL");
        }

        [Fact]
        public async Task Filtered_ThenInclude_filters_orders_and_takes_for_every_included_record()
        {
            _records["test.order"] = new object[] { new { id = 1, line_ids = new[] { 3, 4 } } };
            _records["test.order.line"] = new object[] { new { id = 3, tag_ids = new[] { 7, 8, 9 } }, new { id = 4, tag_ids = new[] { 8 } } };
            // search_read result in query order (code DESC), tag 7 filtered out by Odoo
            _records["test.country"] = new object[] { new { id = 9, code = "PL" }, new { id = 8, code = "DE" } };
            var repository = CreateRepository();

            var result = await repository.Query()
                .Include(x => x.Lines)
                .ThenInclude(x => x.Tags, q => q.Where(x => x.Code, OdooOperator.NotEqualsTo, "CZ").OrderByDescending(x => x.Code).Take(1))
                .ToListAsync();

            var call = _server.ObjectCalls.Single(x => x.Model == "test.country");
            call.ModelMethod.Should().Be("search_read");
            JsonConvert.SerializeObject(call.ModelArgs).Should().Be("[[[\"id\",\"in\",[7,8,9]],[\"code\",\"!=\",\"CZ\"]]]");
            call.Kwargs["order"].Value<string>().Should().Be("code DESC");
            call.Kwargs["limit"].Should().BeNull();
            result.Value.Single().Lines.Select(x => x.Tags.Single().Code).Should().Equal("PL", "DE");
        }

        [Fact]
        public void Include_query_can_be_given_only_once()
        {
            var repository = CreateRepository();

            Action act = () => repository.Query().Include(x => x.Lines).Include(x => x.Lines, q => q.Take(1));

            act.Should().Throw<ArgumentException>().WithMessage("*already included*");
        }

        [Fact]
        public void ThenInclude_query_can_be_given_only_once()
        {
            var repository = CreateRepository();

            Action act = () => repository.Query()
                .Include(x => x.Lines).ThenInclude(x => x.Tags, q => q.Take(1))
                .Include(x => x.Lines).ThenInclude(x => x.Tags, q => q.Take(2));

            act.Should().Throw<ArgumentException>().WithMessage("*already included*");
        }

        [Fact]
        public void Include_requires_navigation_property()
        {
            var repository = CreateRepository();

            Action act = () => repository.Query().Include(x => new TestPartnerOdooModel());

            act.Should().Throw<ArgumentException>().WithMessage("*navigation property*");
        }

        [Fact]
        public void Include_with_invalid_navigation_or_foreign_key_throws()
        {
            var repository = new OdooRepository<TestInvalidIncludeOdooModel>(_server.CreateClient());

            Action withoutSetter = () => repository.Query().Include(x => x.Partner);
            Action collectionWithoutArray = () => repository.Query().Include(x => x.Tags);
            Action referenceWithoutId = () => repository.Query().Include(x => x.Country);

            withoutSetter.Should().Throw<ArgumentException>().WithMessage("*no setter*");
            collectionWithoutArray.Should().Throw<ArgumentException>().WithMessage("*must be long[]*");
            referenceWithoutId.Should().Throw<ArgumentException>().WithMessage("*must be long or long?*");
        }
    }

    [OdooTable("test.invalid.include")]
    public class TestInvalidIncludeOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("partner_id")]
        public long? PartnerId { get; set; }

        [OdooInclude(nameof(PartnerId))]
        public TestPartnerOdooModel Partner { get; }

        [OdooProperty("tag_ids")]
        public long? TagIds { get; set; }

        [OdooInclude(nameof(TagIds))]
        public TestCountryOdooModel[] Tags { get; set; }

        [OdooProperty("country_code")]
        public string CountryCode { get; set; }

        [OdooInclude(nameof(CountryCode))]
        public TestCountryOdooModel Country { get; set; }
    }
}
