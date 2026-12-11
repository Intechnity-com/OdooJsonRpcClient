using System;
using OdooJsonRpcClient;
using OdooJsonRpcClient.Tool;

var error = OdooModelsOptions.Parse(args, Environment.GetEnvironmentVariable, out var options);
if (options.Help)
{
    Console.WriteLine(OdooModelsOptions.Usage);
    return 0;
}
if (error != null)
{
    Console.Error.WriteLine(error);
    Console.Error.WriteLine();
    Console.Error.WriteLine(OdooModelsOptions.Usage);
    return 2;
}

return await new OdooModelsGenerator(new OdooClient(options.ToOdooConfig()), Console.Out).GenerateAsync(options);
