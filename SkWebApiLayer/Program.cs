using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;
using Newtonsoft.Json.Serialization;
using SkWebApiLayer;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// Autofac replaces Autofac.Integration.WebApi: the container fills the controllers through the service provider.
var connectionString = builder.Configuration.GetConnectionString("SampleAppConnection") ?? string.Empty;
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
    SetupRegistration.Bootstrap(containerBuilder, connectionString));

// Web API 2 wrote JSON with Json.NET as declared (PascalCase), and negotiated XML with DataContractSerializer.
builder.Services.AddControllers()
    .AddControllersAsServices()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ContractResolver = new DefaultContractResolver();
    })
    .AddXmlDataContractSerializerFormatters();

// The old application carried no Application Insights key in its files, so telemetry ran only where a key was supplied.
// Application Insights for ASP.NET Core refuses to start without a connection string, so register it only when one is set
// (ApplicationInsights:ConnectionString in appsettings.json or the APPLICATIONINSIGHTS_CONNECTION_STRING variable).
if (!string.IsNullOrWhiteSpace(builder.Configuration["ApplicationInsights:ConnectionString"])
    || !string.IsNullOrWhiteSpace(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
{
    builder.Services.AddApplicationInsightsTelemetry();
}

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SkWebApiLayer", Version = "v1" });
});

var app = builder.Build();

// Same addresses Swashbuckle.Core used: /swagger/docs/v1 and /swagger/ui
app.UseSwagger(c => c.RouteTemplate = "swagger/docs/{documentName}");
app.UseSwaggerUI(c =>
{
    c.RoutePrefix = "swagger/ui";
    c.SwaggerEndpoint("/swagger/docs/v1", "SkWebApiLayer");
});

app.UseRouting();
app.MapControllers();

// The old project served favicon.ico from its root.
app.MapGet("/favicon.ico", (IWebHostEnvironment env) =>
    Results.File(Path.Combine(env.ContentRootPath, "favicon.ico"), "image/x-icon"));

app.Run();
