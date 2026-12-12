# PortaCapena.OdooJsonRpcClient.DependencyInjection

Registers [OdooJsonRpcClient](https://github.com/Intechnity-com/OdooJsonRpcClient) in Microsoft dependency injection, with `HttpClient` from `IHttpClientFactory`.

```C#
services.AddOdooClient(new OdooConfig("http://localhost:8069", "db", "admin", "admin"));

// or from other services, e.g. options
services.AddOdooClient(sp => sp.GetRequiredService<IOptions<MyOdooOptions>>().Value.ToOdooConfig());
```

Inject a repository of any model, or the client:
```C#
public class InvoiceService
{
    public InvoiceService(IOdooRepository<AccountMoveOdooModel> invoices, OdooClient client) { }
}
```

Create a client for another user (settings and HttpClient from the registration):
```C#
public InvoiceService(IOdooClientFactory odooClientFactory)
{
    var client = odooClientFactory.Create(userName, apiKey);
    var invoices = new OdooRepository<AccountMoveOdooModel>(client);
}
```

`AddOdooClient` returns `IHttpClientBuilder`, so the HttpClient can be configured further:
```C#
services.AddOdooClient(config)
        .AddHttpMessageHandler<LoggingHandler>();
```
