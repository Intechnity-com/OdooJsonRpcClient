using System;
using FluentAssertions;
using Newtonsoft.Json;
using OdooJsonRpcClient.Consts;
using OdooJsonRpcClient.Shared.Models.Fake;
using OdooJsonRpcClient.Utils;
using Xunit;

namespace OdooJsonRpcClient.Tests.Request
{
    public class OdooFilterMapperTests
    {
        [Fact]
        public void Property_name_is_mapped_to_odoo_field()
        {
            var filter = OdooFilterMapper.ToOdooExpression<TestPartnerOdooModel>("CountryId", OdooOperator.EqualsTo, 5);

            JsonConvert.SerializeObject(filter).Should().Be("[\"country_id\",\"=\",5]");
        }

        [Fact]
        public void Member_on_left_side()
        {
            var filter = OdooFilterMapper.ToOdooExpression<TestPartnerOdooModel>((object)"Name", OdooOperator.CaseInsensitiveLike, "abc");

            JsonConvert.SerializeObject(filter).Should().Be("[\"name\",\"ilike\",\"abc\"]");
        }

        [Fact]
        public void Member_on_right_side_is_swapped()
        {
            var filter = OdooFilterMapper.ToOdooExpression<TestPartnerOdooModel>((object)5, OdooOperator.EqualsTo, "Color");

            JsonConvert.SerializeObject(filter).Should().Be("[\"color\",\"=\",5]");
        }

        [Fact]
        public void Two_expressions_are_joined_with_operator()
        {
            var left = new object[] { "Name", OdooOperator.EqualsTo, "a" };
            var right = new object[] { "Color", OdooOperator.GreaterThan, 1 };

            var filter = OdooFilterMapper.ToOdooExpression<TestPartnerOdooModel>(left, OdooOperator.Or, right);

            JsonConvert.SerializeObject(filter).Should().Be("[[\"name\",\"=\",\"a\"],\"|\",[\"color\",\">\",1]]");
        }

        [Fact]
        public void Invalid_array_expressions_throw()
        {
            Action act = () => OdooFilterMapper.ToOdooExpression<TestPartnerOdooModel>(new object[] { "Name" }, OdooOperator.Or, new object[] { "Color" });

            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Two_values_without_member_throw()
        {
            Action act = () => OdooFilterMapper.ToOdooExpression<TestPartnerOdooModel>((object)1, OdooOperator.EqualsTo, 2);

            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Path_expression_joins_fields_with_dot()
        {
            var filter = OdooFilterMapper.ToOdooPathExpression(OdooOperator.EqualsTo, "PL", "partner_id", "country_id", "code");

            JsonConvert.SerializeObject(filter).Should().Be("[\"partner_id.country_id.code\",\"=\",\"PL\"]");
        }

        [Fact]
        public void Path_expression_without_fields_throws()
        {
            Action empty = () => OdooFilterMapper.ToOdooPathExpression(OdooOperator.EqualsTo, "PL");
            Action nullPath = () => OdooFilterMapper.ToOdooPathExpression(OdooOperator.EqualsTo, "PL", null);

            empty.Should().Throw<ArgumentException>();
            nullPath.Should().Throw<ArgumentException>();
        }

#pragma warning disable CS0618 // obsolete names kept for backward compatibility
        [Fact]
        public void Obsolete_names_create_the_same_filters()
        {
            var byName = OdooFilterMapper.ToOdooExpresion<TestPartnerOdooModel>("CountryId", OdooOperator.EqualsTo, 5);
            var byObjects = OdooFilterMapper.ToOdooExpresion<TestPartnerOdooModel>((object)"CountryId", OdooOperator.EqualsTo, 5);
            var byPath = OdooFilterMapper.ToOdooPathExpresion(OdooOperator.EqualsTo, "PL", "country_id", "code");

            JsonConvert.SerializeObject(byName).Should().Be("[\"country_id\",\"=\",5]");
            JsonConvert.SerializeObject(byObjects).Should().Be("[\"country_id\",\"=\",5]");
            JsonConvert.SerializeObject(byPath).Should().Be("[\"country_id.code\",\"=\",\"PL\"]");
        }
#pragma warning restore CS0618
    }
}
