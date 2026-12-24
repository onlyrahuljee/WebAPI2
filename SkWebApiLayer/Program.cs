using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.OpenApi;
using SkSampleDataAccessLayer.DataAccess;
using SkSampleDataAccessLayer.DataAccess.Interfaces;
using SkSampleDataAccessLayer.DataAccess.Repositories;
using SkSampleDataAccessLayer.Implementations;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("SampleAppConnection");

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory(containerBuilder =>
{
    containerBuilder.RegisterType<SkAppContext>()
        .InstancePerLifetimeScope()
        .UsingConstructor(typeof(string))
        .WithParameter("connectName", connectionString);

    containerBuilder.RegisterGeneric(typeof(BaseRepository<,>))
        .As(typeof(IRepository<>))
        .InstancePerDependency();

    containerBuilder.RegisterType<DepartmentRepository>()
        .AsImplementedInterfaces()
        .InstancePerLifetimeScope()
        .PropertiesAutowired();

    containerBuilder.RegisterType<EmployeeRepository>()
        .AsImplementedInterfaces()
        .InstancePerLifetimeScope()
        .PropertiesAutowired();

    containerBuilder.RegisterType<SkAppService>()
        .AsImplementedInterfaces()
        .InstancePerLifetimeScope();
}));

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        // Keep PascalCase property names (as declared in the contracts), matching the
        // output of Web API 2, which serialized with Json.NET defaults.
        options.UseMemberCasing();
    });

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "SkWebApiLayer", Version = "v1" });
});

var app = builder.Build();

app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "SkWebApiLayer v1");
});

app.MapControllers();

app.MapControllerRoute(
    name: "DefaultApi",
    pattern: "api/{controller}/{id?}");

app.Run();
