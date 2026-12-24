using System;
using System.IO;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;
using Newtonsoft.Json.Serialization;
using SkWebApiLayer;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("SampleAppConnection")
    ?? throw new InvalidOperationException("The connection string 'SampleAppConnection' is not configured.");

// Autofac replaces the built-in container (it is what AutofacDiBootstrapper filled in Global.asax).
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(container => SetupRegistration.Bootstrap(container, connectionString));

// Web API 2 wrote JSON with Json.NET and the property names as declared (PascalCase).
builder.Services
    .AddControllers(options =>
    {
        // Web API wrote string results (such as the BadRequest message) as JSON strings.
        options.OutputFormatters.RemoveType<StringOutputFormatter>();
    })
    .AddNewtonsoftJson(options => options.SerializerSettings.ContractResolver = new DefaultContractResolver());

builder.Services.AddApplicationInsightsTelemetry();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SkWebApiLayer", Version = "v1" });
});

var app = builder.Build();

// Swagger was served at /swagger (UI) and /swagger/docs/v1 (document) by Swashbuckle 5.
app.UseSwagger(c => c.RouteTemplate = "swagger/docs/{documentName}");
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/docs/v1", "SkWebApiLayer"));

app.MapGet("/favicon.ico", (IWebHostEnvironment env) =>
    Results.File(Path.Combine(env.ContentRootPath, "favicon.ico"), "image/x-icon"));

app.MapControllers();

app.Run();
