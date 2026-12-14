using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Newtonsoft.Json;
using OdooJsonRpcClient.Request;
using OdooJsonRpcClient.Shared.Models.Fake;
using OdooJsonRpcClient.Tests.Infrastructure;
using Xunit;

namespace OdooJsonRpcClient.Tests.Request
{
    public class OdooWherePredicateTests
    {
        private static string Domain(OdooQuery<TestPartnerOdooModel> query) => JsonConvert.SerializeObject(query.Filters);
        private static string Domain(OdooQuery<TestOrderOdooModel> query) => JsonConvert.SerializeObject(query.Filters);

        [Fact]
        public void Comparisons_are_translated()
        {
            var limit = 100.0;

            var query = OdooQuery<TestPartnerOdooModel>.Create().Where(x => x.Name == "A" && x.CreditLimit > limit && x.Id <= 5 && x.Color != 3);

            Domain(query).Should().Be("[\"&\",\"&\",\"&\",[\"name\",\"=\",\"A\"],[\"credit_limit\",\">\",100.0],[\"id\",\"<=\",5],[\"color\",\"!=\",3]]");
        }

        [Fact]
        public void Or_and_not_use_polish_notation()
        {
            var query = OdooQuery<TestPartnerOdooModel>.Create().Where(x => x.IsCompany && (x.Name == "A" || !(x.Id == 1)));

            Domain(query).Should().Be("[\"&\",[\"is_company\",\"=\",true],\"|\",[\"name\",\"=\",\"A\"],\"!\",[\"id\",\"=\",1]]");
        }

        [Fact]
        public void Value_on_left_side_flips_operator()
        {
            var query = OdooQuery<TestPartnerOdooModel>.Create().Where(x => 10 < x.Id);

            Domain(query).Should().Be("[[\"id\",\">\",10]]");
        }

        [Fact]
        public void Null_is_sent_as_false()
        {
            var query = OdooQuery<TestPartnerOdooModel>.Create().Where(x => x.CountryId == null || x.ParentId.HasValue);

            Domain(query).Should().Be("[\"|\",[\"country_id\",\"=\",false],[\"parent_id\",\"!=\",false]]");
        }

        [Fact]
        public void Enum_is_sent_as_odoo_value()
        {
            var query = OdooQuery<TestPartnerOdooModel>.Create().Where(x => x.Type == TestPartnerTypeOdooEnum.InvoiceAddress);

            Domain(query).Should().Be("[[\"type\",\"=\",\"invoice\"]]");
        }

        [Fact]
        public void Nullable_value_and_navigation_path_are_translated()
        {
            var query = OdooQuery<TestPartnerOdooModel>.Create().Where(x => x.CountryId.Value == 5 && x.Country.Code == "PL");

            Domain(query).Should().Be("[\"&\",[\"country_id\",\"=\",5],[\"country_id.code\",\"=\",\"PL\"]]");
        }

        [Fact]
        public void String_methods_use_like()
        {
            var query = OdooQuery<TestPartnerOdooModel>.Create().Where(x => x.Name.Contains("a") || x.Name.StartsWith("b") || x.Name.EndsWith("c"));

            Domain(query).Should().Be("[\"|\",\"|\",[\"name\",\"like\",\"a\"],[\"name\",\"=like\",\"b%\"],[\"name\",\"=like\",\"%c\"]]");
        }

        [Fact]
        public void Contains_of_values_and_of_ids_field_use_in()
        {
            var ids = new List<long> { 1, 2 };
            var types = new[] { TestPartnerTypeOdooEnum.Contact };

            var query = OdooQuery<TestPartnerOdooModel>.Create().Where(x => ids.Contains(x.Id) && types.Contains(x.Type.Value) && x.CategoryId.Contains(7));

            Domain(query).Should().Be("[\"&\",\"&\",[\"id\",\"in\",[1,2]],[\"type\",\"in\",[\"contact\"]],[\"category_id\",\"in\",[7]]]");
        }

        [Fact]
        public void Any_with_one_condition_uses_field_path()
        {
            var query = OdooQuery<TestOrderOdooModel>.Create().Where(x => x.Lines.Any(l => l.Country.Code == "PL"));

            Domain(query).Should().Be("[[\"line_ids.country_id.code\",\"=\",\"PL\"]]");
        }

        [Fact]
        public void Any_with_more_conditions_uses_any_operator()
        {
            var query = OdooQuery<TestOrderOdooModel>.Create().Where(x => x.Lines.Any(l => l.Name == "A" && l.CountryId == 5));

            Domain(query).Should().Be("[[\"line_ids\",\"any\",[\"&\",[\"name\",\"=\",\"A\"],[\"country_id\",\"=\",5]]]]");
        }

        [Fact]
        public void Not_any_all_and_any_without_condition_are_translated()
        {
            var query = OdooQuery<TestOrderOdooModel>.Create().Where(x => !x.Lines.Any(l => l.Name == "A") && x.Lines.All(l => l.CountryId == 5) && x.Tags.Any());

            Domain(query).Should().Be("[\"&\",\"&\",[\"line_ids\",\"not any\",[[\"name\",\"=\",\"A\"]]],[\"line_ids\",\"not any\",[\"!\",[\"country_id\",\"=\",5]]],[\"tag_ids\",\"!=\",false]]");
        }

        [Fact]
        public void Several_where_calls_are_joined_with_and()
        {
            var query = OdooQuery<TestPartnerOdooModel>.Create().Where(x => x.Id == 1 || x.Id == 2).Where(x => x.IsCompany);

            Domain(query).Should().Be("[\"|\",[\"id\",\"=\",1],[\"id\",\"=\",2],[\"is_company\",\"=\",true]]");
        }

        [Fact]
        public void Unsupported_condition_throws()
        {
            Action compareFields = () => OdooQuery<TestPartnerOdooModel>.Create().Where(x => x.Id == x.ParentId);
            Action method = () => OdooQuery<TestPartnerOdooModel>.Create().Where(x => x.Name.ToUpper() == "A");
            Action stringMethod = () => OdooQuery<TestPartnerOdooModel>.Create().Where(x => x.Name.Equals("A"));
            Action conditional = () => OdooQuery<TestPartnerOdooModel>.Create().Where(x => x.Id > 0 ? x.IsCompany : false);

            compareFields.Should().Throw<NotSupportedException>();
            method.Should().Throw<NotSupportedException>();
            stringMethod.Should().Throw<NotSupportedException>().WithMessage("*Method 'Equals'*");
            conditional.Should().Throw<NotSupportedException>().WithMessage("*Condition*");
        }

        [Fact]
        public async Task Query_builder_sends_translated_domain()
        {
            var server = new FakeOdooServer();
            var repository = new OdooRepository<TestPartnerOdooModel>(server.CreateClient());

            await repository.Query().Where(x => x.IsCompany || x.Name == "A").ToListAsync();

            server.ObjectCalls.Single().ModelArgs[0].ToString(Formatting.None).Should().Be("[\"|\",[\"is_company\",\"=\",true],[\"name\",\"=\",\"A\"]]");
        }
    }
}
