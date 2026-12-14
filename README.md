# OdooJsonRpcClient

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://github.com/Intechnity-com/OdooJsonRpcClient/blob/master/LICENSE.md)
[![NuGet package](https://img.shields.io/nuget/v/PortaCapena.OdooJsonRpcClient?color=blue&logo=NuGet&label=NuGet%20Package)](https://www.nuget.org/packages/PortaCapena.OdooJsonRpcClient)
[![Nuget](https://img.shields.io/nuget/dt/PortaCapena.OdooJsonRpcClient?logo=NuGet&label=Downloads)](https://www.nuget.org/packages/PortaCapena.OdooJsonRpcClient)
[![example workflow](https://github.com/Intechnity-com/OdooJsonRpcClient/actions/workflows/pr_build.yml/badge.svg?branch=master&event=push)](https://github.com/Intechnity-com/OdooJsonRpcClient/actions/workflows/pr_build.yml)
[![example workflow](https://github.com/Intechnity-com/OdooJsonRpcClient/actions/workflows/codeql-analysis.yml/badge.svg)](https://github.com/Intechnity-com/OdooJsonRpcClient/actions/workflows/codeql-analysis.yml)
![badge](https://img.shields.io/endpoint?url=https://raw.githubusercontent.com/Intechnity-com/OdooJsonRpcClient/badges/code-coverage.json)

OdooJsonRpcClient is a C# library (.NET Standard) for communication with Odoo.


## Installation

Use the package manager console, nuget package manager or check on
[NuGet.org](https://www.nuget.org/packages/PortaCapena.OdooJsonRpcClient/)

```bash
Install-Package PortaCapena.OdooJsonRpcClient
```




## First steps

Start your work with check version of Odoo. To this request You need only a valid url address.
```C#
var config = new OdooConfig(
        apiUrl: "https://odoo-api-url.com", //  "http://localhost:8069"
        dbName: "odoo-db-name",
        userName: "admin",
        password: "admin"
        );

var odooClient = new OdooClient(config);
var versionResult = await odooClient.GetVersionAsync();

```

When U can connect to odoo, try use login method. (There is no need to use this method later. Logging is going on in the background e.g. `OdooClient`, `OdooRepository`)
```C#
var loginResult = await odooClient.LoginAsync();
```

If You have correct data to login, its time to get model that U interested off.

```C#
var tableName = "product.product";
var modelResult = await odooClient.GetModelAsync(tableName);

var model = OdooModelMapper.GetDotNetModel(tableName, modelResult.Value);
```
Method `GetModelAsync` returns model with odoo specification.
Method `GetDotNetModel()` from class `OdooModelMapper` returns string of class declaration that U can create and paste to Your project. Please don't use the models from the example project. Models are different depending on odoo version and added extensions.

Models can also be generated to files with the `odoo-models` tool (package `PortaCapena.OdooJsonRpcClient.Tool`):
```bash
dotnet tool install --global PortaCapena.OdooJsonRpcClient.Tool
odoo-models --url http://localhost:8069 --db my-db --user admin --password admin --model product.product --model res.partner --output Models --namespace MyApp.Odoo
```

```
[OdooTable("product.product")]
public class OdooProductProduct : IOdooModel
{
    [OdooProperty("id")]
    public long Id { get; set; }

    [OdooProperty("display_name")]
    public string DisplayName { get; set; }

    [OdooProperty("price")]
    public double? Price { get; set; }

    // product.template
    [OdooProperty("product_tmpl_id")]
    public int ProductTmplId { get; set; }
    
    [OdooProperty("activity_exception_decoration")]
    public ActivityExceptionDecorationOdooEnum? ActivityExceptionDecoration { get; set; }
    
    ...
}

public enum ActivityExceptionDecorationOdooEnum
{
    [OdooEnum("warning")]
    Alert = 1,

    [OdooEnum("danger")]
    Error = 2,
}
```











## JSON API (Odoo 19+)
Odoo 19+ has a new external API ("JSON-2"); JSON-RPC used by default will be removed in Odoo 22.
Pass `OdooApiProtocol.JsonApi` and use an API key as password - everything else works the same.

```C#
var config = new OdooConfig(
        apiUrl: "https://odoo-api-url.com",
        dbName: "odoo-db-name",
        userName: "admin",
        password: "<API key>",
        protocol: OdooApiProtocol.JsonApi
        );
```

## OdooRepository
#### Read
```C#
var repository = new OdooRepository<ProductProductOdooModel>(config);
var products = await repository.Query().ToListAsync();
```

In Repository U can use `OdooQueryBuilder` to create queries. `Where` takes a C# condition, translated to Odoo domain:
```C#
  var products = await repository.Query()
                .Where(x => x.Name == "test product name" && x.WriteDate >= new DateTime(2020, 12, 2))
                .Select(x => new
                {
                    x.Name,
                    x.Description,
                    x.WriteDate
                })
                .OrderByDescending(x => x.Id)
                .Take(10)
                .ToListAsync();
```

```C#
var invoices = await repository.Query()
               .Where(x => x.State == "posted" && (x.AmountTotal > 100 || x.Partner.Country.Code == "PL"))
               .Where(x => ids.Contains(x.Id) && x.Name.StartsWith("INV"))
               .Where(x => x.InvoiceLines.Any(l => l.PriceUnit > 1000))
               .ToListAsync();
```
`Any` with one condition works in every Odoo version. `Any` with more conditions, `!Any` and `All` need Odoo 17+.

Large sets can be read page by page, without loading all records into memory (Odoo error throws `OdooRequestException`):
```C#
await foreach (var product in repository.Query().Where(x => x.Active).AsAsyncEnumerable(pageSize: 500))
    Console.WriteLine(product.Name);
```

Conditions can also be given with `OdooOperator`:
```C#
  var products = await repository.Query()
                .Where(x => x.Name, OdooOperator.EqualsTo, "test product name")
                .Where(x => x.WriteDate, OdooOperator.GreaterThanOrEqualTo, new DateTime(2020, 12, 2))
                .ToListAsync();
```


#### Create
```C#
var model = OdooDictionaryModel.Create(() => new ProductProductOdooModel()
{
    Name = "test product name"
});

var result = await repository.CreateAsync(model);
```

#### Update
U can update only this fields that U are interested in. For updating many records use `UpdateRangeAsync`.
```C#           
var model = OdooDictionaryModel.Create(() => new ProductProductOdooModel()
{
    Name = "test product name updated"
}); 
var result = await repository.UpdateAsync(model, productId);
```

#### Delete
```C#                        
var deleteProductResult = await repository.DeleteAsync(productId);
```

#### Action
Perform any actions on a model. For example use the code below to confirm a sale order and turn it from a quote to an order.
```C#    
var repository = new OdooRepository<SaleOrderOdooModel>(config);                    
var confirmResult = await repository.ActionAsync<bool>("action_confirm", orderId);
```

#### Validate model
Compare the model class with Odoo (e.g. at application start): missing fields, wrong property types, enum values missing in selections.
```C#
var problems = await repository.ValidateModelAsync();
// problems.Value: e.g. "InvoiceOdooModel.InvoicePdfReportFile: field 'invoice_pdf_report_file' does not exist in 'account.move'."
```






### Deep where
Filter by fields of related records through navigation properties (`[OdooInclude]`, see below), at any depth:
```C#
var invoices = await repository.Query()
               .Where(x => x.Partner.Country.Code == "BE") // partner_id.country_id.code
               .ToListAsync();
```

Without navigation properties, give the related models and their properties:
```C#
var repository = new OdooRepository<ProductProductOdooModel>(config);
var products = await repository.Query()
               .Where<ResCompanyOdooModel>(
                  x => x.CompanyId, 
                     y => y.CountryCode, OdooOperator.EqualsTo, "BE")
               .FirstOrDefaultAsync();
```

```C#
var products = await repository.Query()
               .Where<ResCompanyOdooModel, AccountTaxOdooModel>(
                  x => x.PropertyAccountExpenseId, 
                     y => y.AccountSaleTaxId, 
                        z => z.CountryCode, OdooOperator.EqualsTo, "BE")
               .FirstOrDefaultAsync();
```


### Include (related records)
Load related records into navigation properties, like `Include` / `ThenInclude` in Entity Framework. Add a navigation property with `[OdooInclude]` pointing to its foreign key property:
```C#
[OdooProperty("partner_id")]
public long? PartnerId { get; set; }

[OdooInclude(nameof(PartnerId))]
public ResPartnerOdooModel Partner { get; set; }

[OdooProperty("invoice_line_ids")]
public long[] InvoiceLineIds { get; set; }

[OdooInclude(nameof(InvoiceLineIds))]
public AccountMoveLineOdooModel[] InvoiceLines { get; set; }   // array, List<T> or collection interface
```

```C#
var invoices = await repository.Query()
               .Include(x => x.Partner).ThenInclude(x => x.Country)
               .Include(x => x.InvoiceLines)
               .ToListAsync();
```
Collections can be filtered, ordered and limited with an include query. `Where` / `OrderBy` / `Select` are sent to Odoo, `Skip` / `Take` apply to every record separately (below: 5 lines of every invoice):
```C#
var invoices = await repository.Query()
               .Include(x => x.InvoiceLines, q => q
                  .Where(x => x.DisplayType, OdooOperator.EqualsTo, "product")
                  .OrderByDescending(x => x.PriceUnit)
                  .Take(5))
                  .ThenInclude(x => x.Taxes, q => q.Take(1))
               .ToListAsync();
```
Include reads only fields of the related model class (`SelectSimplifiedModel`). Pass `selectSimplifiedModel: false` to read all fields.


### Sum / Average / Min / Max / GroupBy
Calculated in Odoo (`read_group`), without reading records:
```C#
var total = await repository.Query()
               .Where(x => x.State == "posted")
               .SumAsync(x => x.AmountTotal);          // also AverageAsync, MinAsync, MaxAsync

var perCustomer = await repository.Query()
               .GroupBy(x => x.PartnerId)
               .SumAsync(x => x.AmountTotal);          // or CountAsync()

foreach (var group in perCustomer.Value)
    Console.WriteLine($"{group.Key}: {group.Value} ({group.Count} invoices)");

var perMonth = await repository.Query()
               .GroupBy(x => x.InvoiceDate, OdooDateGroup.Month)   // also Day, Week, Quarter, Year
               .SumAsync(x => x.AmountTotal);          // group.Key is e.g. "December 2026"
```


### Dependency injection
Package `PortaCapena.OdooJsonRpcClient.DependencyInjection` registers the client and repositories of every model, with `HttpClient` from `IHttpClientFactory`:
```C#
services.AddOdooClient(new OdooConfig(url, db, user, password));

public InvoiceService(IOdooRepository<AccountMoveOdooModel> invoices) { }
```

To call as another user use `repository.ForUser(userName, apiKey)` or inject `IOdooClientFactory`:
```C#
var client = odooClientFactory.Create(userName, apiKey);
var invoices = new OdooRepository<AccountMoveOdooModel>(client);
```








## OdooClient
OdooRepository is a wrapper for OdooClient. This class give option for building more advanced requests or not implemented in this library.

Client for another user with the same settings and HttpClient:
```C#
var userClient = client.ForUser("jan", "api-key");
var userInvoices = invoiceRepository.ForUser("jan", "api-key");
```



## IOdooCreateModel
If we create an object instance that we want to pass to odoo but do not fill all fields, they will be automatically assigned default values (Create and update methods). In this case is impossible to distinguish whether we want to set null value or not touch this property. The first solution for that is create models based on odoo model with only fields that we want to use. To that use `IOdooCreateModel` interface. To not create multiple models use `OdooDictionaryModel`.

```C#                        
[OdooTable("product.product")]
public class OdooCreateProduct : IOdooCreateModel
{
    [OdooProperty("name")]
    public string Name { get; set; }
}
```

```C#                        
var model = new OdooCreateProduct()
{
     Name = "Prod test Kg",
};

var createResult = await repository.CreateAsync(model);
```

To skip a field when it is null, use `[OdooProperty("description", IgnoreNull = true)]`.






## OdooDictionaryModel
This class is second solution for the problem of passing models with default or null values to odoo.

```C#                        
var model = OdooDictionaryModel.Create(() => new ProductProductOdooModel()
{
    Name = "test name",
    Description = "test description",
});

if(condition)
    model.Add(x => x.WriteDate, new DateTime());

var createResult = await odooRepository.CreateAsync(model);
```

or 
```C#                        
 var model2 = new OdooDictionaryModel("res.partner") {
                { "name", "test name" },
                { "country_id", 20 },
                { "city", "test city" },
                { "zip", "12345" },
                { "street", "test address" },
                { "company_type", "company" },
            };
var odooClient = new OdooClient(TestConfig);

var createResult = await odooClient.CreateAsync(model2);
```




## OdooContext
Context is mainly used to send to odoo values such as **language** or **time zone**, but U can use it for more advanced requests. U can set it in `OdooConfig` for multiple usage or only once adding it to request as parameter (also in repository query).

```C#  
var context = new OdooContext("pl_PL");
context.Language = "nl_BE";

var id = await odooRepository.CreateAsync(model, context);
``` 



## Advanced queries
To make Your queries faster use `Select` method and get only fields that U are interested of. If U reduced the amount of field in your models use `SelectSimplifiedModel()`.


### OdooFilter
For more advanced queries U can use `OdooFilter` or OdooFilterOfT. To use `or` try:
```C#
var filter = OdooFilter<ResCompanyOdooModel>.Create()
                .Or()
                .EqualTo(x => x.Name, "My Company (San Francisco)")
                .EqualTo(x => x.Name, "PL Company");    

var filter = OdooFilter.Create()
                .Or()
                .EqualTo("name", "My Company (San Francisco)")
                .EqualTo("name", "PL Company");

var products = await repository.Query()
               .Where(filter)
               .ToListAsync();
```


## Odoo Request and Result models examples
#### Request 
```json
{
   "id":948165322,
   "jsonrpc":"2.0",
   "method":"call",
   "params":{
      "service":"object",
      "method":"execute",
      "args":[
         "odoo_db_name",
         2,
         "odoo_user_name",
         "product.product",
         "search_read",
         [
            [
               "name",
               "=",
               "Bioboxen 610l"
            ],
            [
               "write_date",
               ">=",
               "2020-12-02 00:00:00"
            ]
         ],
         [
            "name",
            "description",
            "write_date"
         ]
      ]
   }
}
```

#### Result
```json
{
   "jsonrpc":"2.0",
   "id":948165322,
   "result":[
      {
         "id":324,
         "name":"Bioboxen 610l",
         "description":false,
         "write_date":"2020-12-02 08:47:08"
      }
   ]
}
```



## Invoice PDF
```C#
var wizardRepository = new OdooRepository<AccountMoveSendWizardOdooModel>(config);
var wizardId = await wizardRepository.CreateAsync(OdooDictionaryModel.Create(() => new AccountMoveSendWizardOdooModel()
{
    MoveId = invoiceId,
    SendingMethods = new string[0]
}));
await wizardRepository.ActionAsync<object>("action_send_and_print", wizardId.Value);

var invoiceRepository = new OdooRepository<AccountMoveOdooModel>(config);
var invoice = await invoiceRepository.Query().ById(invoiceId).FirstAsync();
var pdf = Convert.FromBase64String(invoice.Value.InvoicePdfReportFile);
```



## Migration from PortaCapena.OdooJsonRpcClient (1.x)
Since 2.0 the namespaces have no `PortaCapena` prefix (the package id stays `PortaCapena.OdooJsonRpcClient`). Replace `PortaCapena.OdooJsonRpcClient` with `OdooJsonRpcClient` in `using` directives.

Renamed:
- `IOdooAtributtesModel` → `IOdooAttributesModel`, `OdooAtributtesModelExtensions` → `OdooAttributesModelExtensions`
- `OdooOperation.OnChage` (`"onchage"`) → `OdooOperation.OnChange` (`"onchange"`)
- `[EnumMember(Value = "draft")]` → `[OdooEnum("draft")]` (no `System.Runtime.Serialization` using; `EnumMember` still works)
- static `OdooClient.ValidateServerCertificate` → `OdooConfig.ValidateServerCertificate`, static `OdooClient.BasicAuthenticationUsernamePassword` → `OdooConfig.BasicAuthentication` (set per connection)

Removed:
- static `OdooClient` methods taking `OdooConfig` / `userUid` and instance overloads taking `userUid` - use an `OdooClient` instance (it logs in itself), `client.ForUser(userName, password)` for other users; `CallAsync` / `CallAndDeserializeAsync` are now instance methods
- separate `CancellationToken` overloads - `cancellationToken` is now an optional last parameter


## Contributing
Pull requests are welcome. For major changes, please open an issue first to discuss what you would like to change.

Please make sure to update tests as appropriate.

### Running integration tests locally
Integration tests in `OdooJsonRpcClient.Example` need a running Odoo instance. The [`docker`](docker) folder contains one self-contained setup per Odoo version - each has its own `docker-compose.yml`, `seed.py` with test data and database, and they can run at the same time:

| Version | Folder | Url | Database | Login | Used for |
|---|---|---|---|---|---|
| Odoo 15 | [`docker/odoo15`](docker/odoo15) | http://localhost:8069 | `db-test` | `admin` / `admin` | JSON-RPC tests |
| Odoo 19 | [`docker/odoo19`](docker/odoo19) | http://localhost:8070 | `db-test-19` | `admin` / `admin`, API key in `seed.py` | JSON-2 API tests |

```
docker compose -f docker/odoo15/docker-compose.yml up -d     # first start initializes the database (a few minutes)
dotnet test OdooJsonRpcClient.Example
docker compose -f docker/odoo15/docker-compose.yml down -v   # stop and remove all data
```

On first start the database is created with demo data, modules and extra test data from the version's `seed.py` (Odoo 15: accounting, sales, purchase, inventory, coupons, CRM, project, HR, MRP, languages `en_US`, `nl_NL`, `pl_PL`, companies, partners, lot-tracked products, orders, invoice; Odoo 19: sales, purchase, inventory, partners and a fixed API key for `admin`). To change modules or seed data, edit the version's `docker-compose.yml` / `seed.py` and recreate it with `down -v` and `up -d`.
