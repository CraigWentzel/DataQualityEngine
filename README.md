# DataQualityEngine
An ASP.NET Core MVC and Web API application for validating transaction data against configurable business rules, recording validation batches in SQL Server, and reviewing and exporting the results.

## Features

* **Transaction entry:** Submit an individual transaction through the MVC interface.
* **Validation engine:** Apply supplier code, invoice number, positive amount, transaction date and duplicate invoice rules.
* **Batch tracking:** Store validation runs and individual results in SQL Server using Entity Framework Core.
* **Dashboard:** View total, passed and failed records and the overall pass percentage.
* **Batch history and details:** Review past batches, transaction statuses and readable validation errors.
* **Exports:** Download individual batch results as CSV or Excel (`.xlsx`).
* **Web API:** Validate multiple records and retrieve batches or summary statistics.
* **OpenAPI / Swagger UI:** Explore and test API endpoints in development.

## Technology stack

* C# and ASP.NET Core MVC / Web API
* Entity Framework Core with SQL Server
* Razor views, HTML and CSS
* Built-in ASP.NET Core OpenAPI support and Swagger UI
* ClosedXML for Excel exports

## Project structure

|Folder|Purpose|
|-|-|
|`Controllers/`|MVC pages, validation API and export endpoints|
|`Data/`|Entity Framework Core database context|
|`DTOs/`|Request and transaction input models|
|`Models/`|Database entities|
|`Rules/`|Individual business validation rules|
|`Services/`|Validation processing and batch persistence|
|`Views/`|MVC dashboard, transaction form, batch history and details|
|`Migrations/`|Entity Framework Core database migrations|

## Getting started

### Prerequisites

* Visual Studio with ASP.NET Core development tools, or a compatible .NET SDK
* SQL Server (local instance or another accessible SQL Server instance)
* A database account with permissions to create/update the development database

### Setup

1. Clone the repository and open the solution in Visual Studio.
2. Restore NuGet packages and build the solution.
3. Configure the `DataQualityDB` connection string in your local configuration. For example, a local SQL Server using Windows Authentication:

```json
   {
     "ConnectionStrings": {
       "DataQualityDB": "Server=localhost;Database=DataQualityEngineDB;Integrated Security=True;TrustServerCertificate=True;"
     }
   }
   ```

   **Security:** This is a development example, not a production connection string. Do not commit passwords, tokens or real production connection strings. Prefer .NET user secrets or environment variables for sensitive values.

4. Apply existing Entity Framework Core migrations using the Package Manager Console or the .NET CLI (with the project as the working directory):

```bash
   dotnet ef database update
   ```

5. Start the project using its **https** launch profile. Use the port defined in your local `Properties/launchSettings.json`.

### Pages

|Path|Purpose|
|-|-|
|`/Home/Index`|Live dashboard|
|`/Transaction/Index`|Validate a transaction|
|`/Batch/Index`|Batch history|
|`/Batch/Details/1`|Details for batch 1 (if it exists)|
|`/swagger`|API explorer in Development|

### API endpoints

|Method|Route|Purpose|
|-|-|-|
|`POST`|`/api/quality/validate`|Validate and save a batch of transactions|
|`GET`|`/api/quality/batches/{id}`|Retrieve a saved batch|
|`GET`|`/api/quality/summary`|Retrieve overall validation statistics|

Example request to `POST /api/quality/validate`:

```json
{
  "records": \[
    {
      "supplierCode": "SUP001",
      "invoiceNumber": "INV100",
      "amount": 125.50,
      "transactionDate": "2026-12-30"
    },
    {
      "supplierCode": "",
      "invoiceNumber": "INV101",
      "amount": -10,
      "transactionDate": "2026-12-30"
    }
  ]
}
```

The first sample record passes the demonstrated rules; the second reports a required supplier code and a non-positive amount. Actual outcomes also depend on any existing data and rule configuration.

## Exporting results

Open **Batch History**, select **View Details** for a batch, then choose **Export CSV** or **Export Excel**. Each export contains the batch ID, row number, supplier code, invoice number, validation status and stored error details.

## Verification performed

The following workflows were exercised during development:

* Valid and invalid transaction validation
* Saving and retrieving batches from SQL Server
* Dashboard totals and pass percentages
* Not-found response for an unknown batch
* CSV and Excel exports for batches containing both passed and failed records

These are functional checks, not a claim of comprehensive automated test coverage.

## Notes

* The MVC form currently submits one transaction at a time; the API supports a list of records.
* Validation error details are stored as JSON and displayed as readable messages in the batch details view.
* The application is intended as a development and portfolio demonstration. Review authentication, authorisation, secrets handling, logging and deployment configuration before production use.

## Author

Craig Wentzel

