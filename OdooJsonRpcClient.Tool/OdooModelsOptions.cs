using System;
using System.Collections.Generic;
using OdooJsonRpcClient.Consts;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Tool
{
    /// <summary>Command line options of <c>odoo-models</c>.</summary>
    public sealed class OdooModelsOptions
    {
        public const string Usage = @"Generates C# models of Odoo tables for OdooJsonRpcClient.

Usage:
  odoo-models --url <url> --db <database> --user <user> --model <table> [--model <table> ...] [options]

Options:
  --url <url>              Odoo address, e.g. http://localhost:8069
  --db <database>          Database name
  --user <user>            User name (login)
  --password <password>    Password or API key; when not given, ODOO_PASSWORD environment variable is used
  --model <table>          Odoo table, e.g. sale.order; repeat for more tables
  --output <directory>     Directory of generated files (default: current directory)
  --namespace <namespace>  Namespace of generated models (default: OdooModels)
  --protocol <protocol>    jsonrpc (default) or jsonapi (Odoo 19+, password is an API key)
  --no-summary             Without XML comments of properties
  --help                   Shows this help";

        public string Url { get; private set; }
        public string Database { get; private set; }
        public string User { get; private set; }
        public string Password { get; private set; }
        public List<string> Models { get; } = new List<string>();
        public string Output { get; private set; } = ".";
        public string Namespace { get; private set; } = "OdooModels";
        public OdooApiProtocol Protocol { get; private set; } = OdooApiProtocol.JsonRpc;
        public bool AddSummary { get; private set; } = true;
        public bool Help { get; private set; }

        public OdooConfig ToOdooConfig() => new OdooConfig(Url, Database, User, Password, protocol: Protocol);

        /// <summary>Parses arguments; returns error message, or null when they are valid.</summary>
        public static string Parse(string[] args, Func<string, string> getEnvironmentVariable, out OdooModelsOptions options)
        {
            options = new OdooModelsOptions();
            for (var i = 0; i < args.Length; i++)
            {
                var name = args[i];
                if (name == "--help" || name == "-h")
                {
                    options.Help = true;
                    return null;
                }
                if (name == "--no-summary")
                {
                    options.AddSummary = false;
                    continue;
                }
                if (i + 1 >= args.Length)
                    return $"Missing value of '{name}'.";

                var value = args[++i];
                switch (name)
                {
                    case "--url": options.Url = value; break;
                    case "--db": options.Database = value; break;
                    case "--user": options.User = value; break;
                    case "--password": options.Password = value; break;
                    case "--model": options.Models.Add(value); break;
                    case "--output": options.Output = value; break;
                    case "--namespace": options.Namespace = value; break;
                    case "--protocol":
                        if (string.Equals(value, "jsonrpc", StringComparison.OrdinalIgnoreCase)) options.Protocol = OdooApiProtocol.JsonRpc;
                        else if (string.Equals(value, "jsonapi", StringComparison.OrdinalIgnoreCase)) options.Protocol = OdooApiProtocol.JsonApi;
                        else return $"Unknown protocol '{value}', use jsonrpc or jsonapi.";
                        break;
                    default:
                        return $"Unknown option '{name}'.";
                }
            }

            if (string.IsNullOrEmpty(options.Password))
                options.Password = getEnvironmentVariable("ODOO_PASSWORD");

            if (string.IsNullOrEmpty(options.Url)) return "Missing --url.";
            if (string.IsNullOrEmpty(options.Database)) return "Missing --db.";
            if (string.IsNullOrEmpty(options.User)) return "Missing --user.";
            if (string.IsNullOrEmpty(options.Password)) return "Missing --password (or ODOO_PASSWORD environment variable).";
            if (options.Models.Count == 0) return "Missing --model.";
            return null;
        }
    }
}
