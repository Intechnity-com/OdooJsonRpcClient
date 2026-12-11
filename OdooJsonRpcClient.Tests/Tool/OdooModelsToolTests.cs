using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using OdooJsonRpcClient.Consts;
using OdooJsonRpcClient.Tests.Infrastructure;
using OdooJsonRpcClient.Tool;
using Xunit;

namespace OdooJsonRpcClient.Tests.Tool
{
    public class OdooModelsToolTests : IDisposable
    {
        private readonly FakeOdooServer _server = new FakeOdooServer();
        private readonly string _output = Path.Combine(Path.GetTempPath(), "odoo-models-" + Guid.NewGuid().ToString("N"));

        public void Dispose()
        {
            if (Directory.Exists(_output))
                Directory.Delete(_output, true);
        }

        private static string Parse(Dictionary<string, string> environment, out OdooModelsOptions options, params string[] args)
        {
            return OdooModelsOptions.Parse(args, name => environment.TryGetValue(name, out var value) ? value : null, out options);
        }

        [Fact]
        public void Options_are_parsed()
        {
            var error = Parse(new Dictionary<string, string>(), out var options,
                "--url", "http://odoo", "--db", "db", "--user", "admin", "--password", "secret",
                "--model", "sale.order", "--model", "res.partner", "--output", "Models", "--namespace", "App.Odoo", "--protocol", "jsonapi", "--no-summary");

            error.Should().BeNull();
            options.Models.Should().Equal("sale.order", "res.partner");
            options.Output.Should().Be("Models");
            options.Namespace.Should().Be("App.Odoo");
            options.Protocol.Should().Be(OdooApiProtocol.JsonApi);
            options.AddSummary.Should().BeFalse();
            options.ToOdooConfig().ApiUrl.Should().Be("http://odoo");
        }

        [Fact]
        public void Password_is_read_from_environment_variable()
        {
            var error = Parse(new Dictionary<string, string> { ["ODOO_PASSWORD"] = "from-env" }, out var options,
                "--url", "http://odoo", "--db", "db", "--user", "admin", "--model", "sale.order");

            error.Should().BeNull();
            options.Password.Should().Be("from-env");
        }

        [Theory]
        [InlineData("Missing --url.", "--db", "db", "--user", "admin", "--password", "p", "--model", "m")]
        [InlineData("Missing --model.", "--url", "u", "--db", "db", "--user", "admin", "--password", "p")]
        [InlineData("Missing --password (or ODOO_PASSWORD environment variable).", "--url", "u", "--db", "db", "--user", "admin", "--model", "m")]
        [InlineData("Unknown option '--x'.", "--x", "1")]
        [InlineData("Missing value of '--url'.", "--url")]
        [InlineData("Unknown protocol 'soap', use jsonrpc or jsonapi.", "--protocol", "soap")]
        public void Invalid_options_return_error(string expected, params string[] args)
        {
            Parse(new Dictionary<string, string>(), out _, args).Should().Be(expected);
        }

        [Fact]
        public void Help_skips_validation()
        {
            Parse(new Dictionary<string, string>(), out var options, "--help").Should().BeNull();
            options.Help.Should().BeTrue();
        }

        [Fact]
        public async Task Generator_writes_file_with_usings_and_namespace()
        {
            _server.OnObjectCall = r => FakeOdooServer.Result(new Dictionary<string, object>
            {
                ["id"] = new { type = "integer", @string = "ID", required = false },
                ["name"] = new { type = "char", @string = "Name", required = true },
            });
            Parse(new Dictionary<string, string>(), out var options, "--url", "u", "--db", "db", "--user", "admin", "--password", "p", "--model", "sale.order", "--output", _output, "--namespace", "App.Odoo");
            var log = new StringWriter();

            var exitCode = await new OdooModelsGenerator(_server.CreateClient(), log).GenerateAsync(options);

            exitCode.Should().Be(0);
            var code = File.ReadAllText(Path.Combine(_output, "SaleOrderOdooModel.cs"));
            code.Should().Contain("using OdooJsonRpcClient.Attributes;")
                .And.Contain("namespace App.Odoo")
                .And.Contain("    [OdooTable(\"sale.order\")]")
                .And.Contain("public string Name { get; set; }");
            log.ToString().Should().Contain("sale.order: ");
        }

        [Fact]
        public async Task Failed_model_is_reported_and_others_are_generated()
        {
            _server.OnObjectCall = r => r.Model == "missing.model"
                ? FakeOdooServer.Error("builtins.KeyError", "missing.model")
                : FakeOdooServer.Result(new Dictionary<string, object> { ["id"] = new { type = "integer", @string = "ID" } });
            Parse(new Dictionary<string, string>(), out var options, "--url", "u", "--db", "db", "--user", "admin", "--password", "p", "--model", "missing.model", "--model", "res.partner", "--output", _output);
            var log = new StringWriter();

            var exitCode = await new OdooModelsGenerator(_server.CreateClient(), log).GenerateAsync(options);

            exitCode.Should().Be(1);
            log.ToString().Should().Contain("missing.model: ");
            File.Exists(Path.Combine(_output, "ResPartnerOdooModel.cs")).Should().BeTrue();
            File.Exists(Path.Combine(_output, "MissingModelOdooModel.cs")).Should().BeFalse();
        }
    }
}
