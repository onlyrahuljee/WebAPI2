# M-UPGRADE: webapi22

## Job
- Application: webapi22; component: webapi22
- Stack: ASP.NET Web API 2; build tool: MSBuild (now the .NET SDK)
- Current version: .NET Framework 4.5.1; target version: .NET 10.0 (ASP.NET Core)

## Analysis summary
- Total issues 56: 5 critical, 42 high, 9 medium, 0 low
- Estimated effort 24-40 hours; migration complexity Medium
- Deprecated APIs found 14; breaking changes 40; compatibility score 25
- 1 controller, 0 views, 36 packages analysed

## Analysis issues
| id | severity | category | title | file (line) | remediation |
|---|---|---|---|---|---|
| issue-1 | critical | mvc-migration | Web project is a .NET Framework 4.5.1 web application project | SkWebApiLayer/SkSampleWebApiLayer.csproj (18) | SDK-style Microsoft.NET.Sdk.Web net10.0 project with PackageReference items |
| issue-2 | high | package-compatibility | Build imports for the old compiler packages and WebApplication targets | SkWebApiLayer/SkSampleWebApiLayer.csproj (3) | Remove the Imports and old targets |
| issue-3 | critical | mvc-migration | Global.asax application file | SkWebApiLayer/Global.asax (1) | Delete; start-up in Program.cs |
| issue-4 | critical | system-web | WebApiApplication derives from System.Web.HttpApplication | SkWebApiLayer/Global.asax.cs (12) | Delete the class |
| issue-5 | medium | mvc-migration | AreaRegistration.RegisterAllAreas call | SkWebApiLayer/Global.asax.cs (16) | Delete the call |
| issue-6 | critical | system-web | GlobalConfiguration.Configure(WebApiConfig.Register) start-up | SkWebApiLayer/Global.asax.cs (17) | AddControllers + AddNewtonsoftJson + MapControllers |
| issue-7 | high | mvc-migration | Autofac bootstrap called from Application_Start | SkWebApiLayer/Global.asax.cs (18) | AutofacServiceProviderFactory in Program.cs |
| issue-8 | high | mvc-migration | Attribute routing enabled through HttpConfiguration | SkWebApiLayer/App_Start/WebApiConfig.cs (15) | MapControllers |
| issue-9 | high | mvc-migration | Conventional route api/{controller}/{id} through MapHttpRoute | SkWebApiLayer/App_Start/WebApiConfig.cs (17) | Delete; keep the attribute route |
| issue-10 | medium | mvc-migration | FilterConfig uses System.Web.Mvc HandleErrorAttribute | SkWebApiLayer/App_Start/FilterConfig.cs (10) | Delete the dead class |
| issue-11 | high | package-compatibility | RegisterApiControllers from Autofac.Integration.WebApi | SkWebApiLayer/App_Start/AutofacDiBootstrapper.cs (22) | Delete the call |
| issue-12 | high | system-web | AutofacWebApiDependencyResolver set on GlobalConfiguration | SkWebApiLayer/App_Start/AutofacDiBootstrapper.cs (25) | Register through AutofacServiceProviderFactory |
| issue-13 | high | configuration | Connection string read with ConfigurationManager from web.config | SkWebApiLayer/App_Start/SetupRegistration.cs (19) | Pass IConfiguration connection string |
| issue-14 | critical | mvc-migration | EmployeeController derives from System.Web.Http.ApiController | SkWebApiLayer/Controllers/EmployeeController.cs (13) | ControllerBase |
| issue-15 | high | mvc-migration | IHttpActionResult return type and result helpers | SkWebApiLayer/Controllers/EmployeeController.cs (23) | IActionResult |
| issue-16 | high | mvc-migration | [FromUri] model binding of PagingModel | SkWebApiLayer/Controllers/EmployeeController.cs (23) | [FromQuery] |
| issue-17 | medium | breaking-change | JSON property names change from PascalCase to camelCase | SkWebApiLayer/Controllers/EmployeeController.cs (37) | Json.NET with DefaultContractResolver |
| issue-18 | high | system-web | WebActivatorEx PreApplicationStartMethod for Swagger | SkWebApiLayer/App_Start/SwaggerConfig.cs (6) | Register in Program.cs |
| issue-19 | high | package-compatibility | Swashbuckle.Core EnableSwagger on GlobalConfiguration | SkWebApiLayer/App_Start/SwaggerConfig.cs (16) | Swashbuckle.AspNetCore |
| issue-20 | medium | configuration | entityFramework configuration section in web.config | SkWebApiLayer/Web.config (10) | DbConfiguration class |
| issue-21 | high | configuration | connectionStrings in web.config | SkWebApiLayer/Web.config (25) | appsettings.json |
| issue-22 | high | system-web | ApplicationInsights HTTP module in system.web httpModules | SkWebApiLayer/Web.config (38) | AddApplicationInsightsTelemetry |
| issue-23 | medium | system-web | system.webServer handlers with TransferRequestHandler | SkWebApiLayer/Web.config (43) | Generated web.config at publish |
| issue-24 | high | system-web | system.webServer modules for telemetry | SkWebApiLayer/Web.config (49) | Delete modules block |
| issue-25 | high | mvc-migration | Data access project targets .NET Framework 4.5.1 | SkSampleDataAccessLayer/SkSampleDataAccessLayer.csproj (12) | SDK-style net10.0 |
| issue-26 | medium | mvc-migration | Contracts project targets .NET Framework 4.5.1 | SkSampleContractsLayer/SkSampleContractsLayer.csproj (12) | SDK-style net10.0 |
| issue-27 | high | mvc-migration | Test project targets .NET Framework 4.5.1 with no test SDK | SkSampleApplicationTests/SkSampleApplicationTests.csproj (13) | SDK-style net10.0 with test SDK and adapter |
| issue-28 | medium | configuration | Data access App.config with entityFramework section and connection string | SkSampleDataAccessLayer/App.config (5) | Delete; DbConfiguration class |
| issue-29 | high | package-compatibility | EntityFramework 6.2.0 in the web project | SkWebApiLayer/packages.config (8) | EntityFramework 6.5.x PackageReference |
| issue-30 | high | package-compatibility | EntityFramework 6.2.0 in the data access project | SkSampleDataAccessLayer/packages.config (4) | EntityFramework 6.5.x PackageReference |
| issue-31 | high | package-compatibility | EntityFramework 6.2.0 in the test project | SkSampleApplicationTests/packages.config (4) | EntityFramework 6.5.x (through the data access project) |
| issue-32 | high | package-compatibility | Antlr 3.5.0.2 package | SkWebApiLayer/packages.config (3) | Remove |
| issue-33 | high | package-compatibility | Autofac.WebApi 3.1.0 package | SkWebApiLayer/packages.config (5) | Autofac.Extensions.DependencyInjection |
| issue-34 | high | package-compatibility | Autofac.WebApi2 4.2.0 package | SkWebApiLayer/packages.config (6) | Autofac.Extensions.DependencyInjection |
| issue-35..40 | high | package-compatibility | Microsoft.ApplicationInsights Agent.Intercept, DependencyCollector, PerfCounterCollector, Web, WindowsServer, WindowsServer.TelemetryChannel | SkWebApiLayer/packages.config (11-16) | Microsoft.ApplicationInsights.AspNetCore |
| issue-41 | high | package-compatibility | Microsoft.AspNet.Mvc 5.2.4 | SkWebApiLayer/packages.config (17) | Remove |
| issue-42 | high | package-compatibility | Microsoft.AspNet.Razor 3.2.4 | SkWebApiLayer/packages.config (18) | Remove |
| issue-43 | high | package-compatibility | Microsoft.AspNet.TelemetryCorrelation 1.0.0 | SkWebApiLayer/packages.config (19) | Remove |
| issue-44 | high | package-compatibility | Microsoft.AspNet.Web.Optimization 1.1.3 | SkWebApiLayer/packages.config (20) | Remove |
| issue-45 | high | package-compatibility | Microsoft.AspNet.WebApi 5.2.4 meta package | SkWebApiLayer/packages.config (21) | Remove |
| issue-46 | high | package-compatibility | Microsoft.AspNet.WebApi.Core 5.2.4 | SkWebApiLayer/packages.config (23) | Remove; ControllerBase |
| issue-47 | high | package-compatibility | Microsoft.AspNet.WebApi.HelpPage 5.2.4 | SkWebApiLayer/packages.config (24) | Swagger UI |
| issue-48 | high | package-compatibility | Microsoft.AspNet.WebApi.WebHost 5.2.4 | SkWebApiLayer/packages.config (25) | Remove |
| issue-49 | high | package-compatibility | Microsoft.AspNet.WebPages 3.2.4 | SkWebApiLayer/packages.config (26) | Remove |
| issue-50 | medium | package-compatibility | Microsoft.CodeDom.Providers.DotNetCompilerPlatform 1.0.8 | SkWebApiLayer/packages.config (27) | Remove |
| issue-51 | medium | package-compatibility | Microsoft.Net.Compilers 2.6.1 | SkWebApiLayer/packages.config (28) | Remove |
| issue-52 | high | package-compatibility | Microsoft.Web.Infrastructure 1.0.0.0 | SkWebApiLayer/packages.config (29) | Remove |
| issue-53 | high | package-compatibility | Swashbuckle 5.6.0 | SkWebApiLayer/packages.config (32) | Swashbuckle.AspNetCore |
| issue-54 | high | package-compatibility | Swashbuckle.Core 5.6.0 | SkWebApiLayer/packages.config (33) | Swashbuckle.AspNetCore |
| issue-55 | high | package-compatibility | WebActivatorEx 2.0 | SkWebApiLayer/packages.config (35) | Remove |
| issue-56 | high | package-compatibility | WebGrease 1.6.0 | SkWebApiLayer/packages.config (36) | Remove |

(Descriptions in the analysis report: each issue names the old API or package that has no .NET 10 build and the remediation shown above.)

## Dependencies
- Incompatible: the net45 / System.Web packages listed in issue-32 to issue-56 (removed).
- Upgradeable: Autofac 4.8.1, Newtonsoft.Json 11.0.1, NUnit 3.10.1, Microsoft.AspNet.WebApi.Client 5.2.4, Microsoft.ApplicationInsights 2.5.1, System.Diagnostics.DiagnosticSource 4.4.1, bootstrap 3.3.7, jQuery 3.3.1, Modernizr 2.8.3 (the last three carry no files in this API project).
- Build-tool analysis: old-style MSBuild projects with HintPath references and packages.config; now SDK-style projects built with dotnet build.

## Transformation summary
- updatesCompleted 12, updatesFailed 2, filesModified 29, successRate 86
- Every project targets net10.0 and builds with 0 warnings and 0 errors. The 8 NUnit tests ran and failed on the missing SQL Server database. The application started from a throwaway copy with no database.

## Changes made
- Web project to SDK-style Microsoft.NET.Sdk.Web net10.0 (SkWebApiLayer/SkSampleWebApiLayer.csproj), issues 1, 2, 50, 51.
- Global.asax, WebApiConfig, FilterConfig replaced by Program.cs (Json.NET PascalCase, MapControllers, favicon), issues 3-6, 8-10, 17.
- Autofac via AutofacServiceProviderFactory; InstancePerRequest became InstancePerLifetimeScope; connection string passed in (SkWebApiLayer/App_Start/SetupRegistration.cs), issues 7, 11-13, 33, 34.
- EmployeeController: ApiController to ControllerBase, [FromUri] to [FromQuery], IHttpActionResult to IActionResult, issues 14-16.
- Swashbuckle 5 to Swashbuckle.AspNetCore (document still at /swagger/docs/v1), issues 18, 19, 47, 53-55.
- Connection string to appsettings.json with Encrypt=False, issue 21.
- EF6 code-based configuration (SkSampleDataAccessLayer/DataAccess/SkAppConfiguration.cs), issues 20, 28.
- Application Insights modules replaced by AddApplicationInsightsTelemetry, issues 22-24, 35-40, 43.
- System.Web-only packages removed, EntityFramework 6.5.1 as PackageReference, issues 29, 32, 41, 42, 44-46, 48, 49, 52, 56.
- Data access and contracts libraries to net10.0, issues 25, 26, 30.
- Test project to net10.0 with Microsoft.NET.Test.Sdk, NUnit 3.14.0, NUnit3TestAdapter 4.6.0, issues 27, 31; test App.config gets Encrypt=False.

## Changes not made
- SkSampleApplicationTests/IntegrationTests/EmployeeRepositoryTest.cs: 8 tests ran, 0 passed, 8 failed, each stopping at "The underlying provider failed on Open ... A network-related or instance-specific error occurred while establishing a connection to SQL Server". They need the SQL Server database; what they assert after the query is untested here.
- SkWebApiLayer/Program.cs: "Started with no database". Pages /favicon.ico, /swagger/index.html, /swagger/docs/v1 answered 200; / answered 404 (as the old API had no root page); /api/employee answered 500 only because the connection string was emptied for the check. Data answers, the 400 answer and telemetry could not be shown without a database.

## Files changed
- Added: SkWebApiLayer/Program.cs, SkWebApiLayer/appsettings.json, SkSampleDataAccessLayer/DataAccess/SkAppConfiguration.cs, M-UPGRADE.md
- Modified: SkWebApiLayer/SkSampleWebApiLayer.csproj, SkWebApiLayer/App_Start/SetupRegistration.cs, SkWebApiLayer/Controllers/EmployeeController.cs, SkWebApiLayer/Controllers/Filters/PagingModel.cs, SkSampleDataAccessLayer/SkSampleDataAccessLayer.csproj, SkSampleContractsLayer/SkSampleContractsLayer.csproj, SkSampleApplicationTests/SkSampleApplicationTests.csproj, SkSampleApplicationTests/App.config
- Deleted: SkWebApiLayer/Global.asax, Global.asax.cs, Web.config, Web.Debug.config, Web.Release.config, packages.config, Properties/AssemblyInfo.cs, App_Start/SwaggerConfig.cs, AutofacDiBootstrapper.cs, WebApiConfig.cs, FilterConfig.cs; SkSampleDataAccessLayer/packages.config, App.config, Properties/AssemblyInfo.cs; SkSampleContractsLayer/Properties/AssemblyInfo.cs; SkSampleApplicationTests/packages.config, Properties/AssemblyInfo.cs

## Build, tests and target
- dotnet build SkSampleApplication.sln: the code compiles, 0 warnings, 0 errors; nothing left out.
- Tests: 8 ran, 0 passed, 8 failed (database missing).
- Start check: ran on the installed .NET 10 runtime with the connection string emptied; ended "start check: running" with no code fault.
- Target check: all 4 projects name net10.0.

## After the upgrade
- ApiController became ControllerBase; Autofac.Integration.WebApi became Autofac.Extensions.DependencyInjection; request-scoped registrations use InstancePerLifetimeScope.
- JSON stays PascalCase; string results stay JSON strings.
- Swagger UI is now at /swagger/index.html; the document stays at /swagger/docs/v1.
- Connection string has Encrypt=False added; choose encryption and a trusted certificate if the SQL Server should be encrypted.
- Set ApplicationInsights:ConnectionString to enable telemetry.
- Run the NUnit tests and a real GET /api/employee call against the SQL Server database.
