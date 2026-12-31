using DataQualityEngine.Data;
using DataQualityEngine.Rules;
using DataQualityEngine.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
    });

// Built-in OpenAPI support
builder.Services.AddOpenApi();

// MVC frontend
builder.Services.AddControllersWithViews();

// Database
builder.Services.AddDbContext<DataQualityDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DataQualityDB")));

// Validation Rules
builder.Services.AddScoped<IValidationRule, SupplierCodeRule>();
builder.Services.AddScoped<IValidationRule, InvoiceNumberRule>();
builder.Services.AddScoped<IValidationRule, PositiveAmountRule>();
builder.Services.AddScoped<IValidationRule, TransactionDateRule>();
builder.Services.AddScoped<IValidationRule, DuplicateInvoiceRule>();

// Validation Service
builder.Services.AddScoped<ValidationService>();

var app = builder.Build();

// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Data Quality Engine API");
    });
}

app.UseHttpsRedirection();

app.MapControllers();

// MVC routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();