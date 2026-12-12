# PortaCapena.OdooJsonRpcClient.Tool

Generates C# models of Odoo tables for [OdooJsonRpcClient](https://github.com/Intechnity-com/OdooJsonRpcClient).

```bash
dotnet tool install --global PortaCapena.OdooJsonRpcClient.Tool

odoo-models --url http://localhost:8069 --db my-db --user admin --password admin \
            --model sale.order --model res.partner --output Models --namespace MyApp.Odoo
```

Every table is written to its own file, e.g. `Models/SaleOrderOdooModel.cs`. Run `odoo-models --help` for all options.
The password can also be given in the `ODOO_PASSWORD` environment variable. For Odoo 19+ JSON API use `--protocol jsonapi` with an API key as password.
