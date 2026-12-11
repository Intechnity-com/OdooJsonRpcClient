using System;
using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using OdooJsonRpcClient.Example.Infrastructure;
using OdooJsonRpcClient.Shared;
using OdooJsonRpcClient.Tool;
using Xunit;

namespace OdooJsonRpcClient.Example.Api
{
    /// <summary>
    /// odoo-models (OdooJsonRpcClient.Tool) on Odoo 19 (docker/odoo19) with the JSON API.
    /// </summary>
    public class ModelsToolIntegrationTestsJsonApi : RequestTestBase
    {
        [Fact]
        public async Task Generated_files_compile()
        {
            var output = Path.Combine(Path.GetTempPath(), "odoo-models-" + Guid.NewGuid().ToString("N"));
            try
            {
                var config = JsonApiTestConfig;
                var error = OdooModelsOptions.Parse(new[]
                {
                    "--url", config.ApiUrl, "--db", config.DbName, "--user", config.UserName, "--password", config.Password,
                    "--model", "account.move", "--model", "res.partner", "--protocol", "jsonapi", "--output", output, "--namespace", "App.Odoo"
                }, _ => null, out var options);
                error.Should().BeNull();

                var exitCode = await new OdooModelsGenerator(new OdooClient(options.ToOdooConfig()), TextWriter.Null).GenerateAsync(options);

                exitCode.Should().Be(0);
                foreach (var file in new[] { "AccountMoveOdooModel.cs", "ResPartnerOdooModel.cs" })
                    GeneratedModelCompiler.Compile(File.ReadAllText(Path.Combine(output, file))).Should().BeEmpty(file);
            }
            finally
            {
                if (Directory.Exists(output))
                    Directory.Delete(output, true);
            }
        }
    }
}
