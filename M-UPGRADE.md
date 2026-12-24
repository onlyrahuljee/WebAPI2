# M-UPGRADE: WebAPI2

## Job

- Application: WebAPI2
- Component: WebAPI2
- Stack: ASP.NET Web API 2
- Build tool: MSBuild
- Current version: 4.5.1
- Target version: 10.0

## Analysis summary

- totalIssues: 57
- criticalIssues: 31
- highIssues: 17
- mediumIssues: 9
- lowIssues: 0
- estimatedEffort: 30-45 hours
- migrationComplexity: Medium
- deprecatedApisFound: 12
- breakingChanges: 48
- compatibilityScore: 25

## Analysis issues

### issue-1 (critical, mvc-migration): Web project is a classic System.Web web application project (.NET Framework 4.5.1)

- filePath: SkWebApiLayer/SkSampleWebApiLayer.csproj
- lineNumber: 0
- description: The csproj is an old-style project (ProjectTypeGuids web application, OutputType Library, TargetFrameworkVersion v4.5.1, HintPath references to System.Web, System.Web.Mvc, System.Web.Http, System.Web.Optimization and others), which cannot build or run on net10.0.
- remediation: Replace the csproj with an SDK-style Microsoft.NET.Sdk.Web project targeting net10.0 and replace the HintPath references with PackageReference items (Autofac.Extensions.DependencyInjection, EntityFramework 6.5.x, Swashbuckle.AspNetCore, Microsoft.AspNetCore.Mvc.NewtonsoftJson, Microsoft.ApplicationInsights.AspNetCore) and keep the ProjectReference items to the Contracts and DataAccess projects and delete the Microsoft.Net.Compilers and DotNetCompilerPlatform imports and the EnsureNuGetPackageBuildImports target and the WebApplication.targets imports and the IIS Express properties and set GenerateAssemblyInfo to false (or delete Properties/AssemblyInfo.cs) so the existing assembly attributes do not duplicate, and keep the project listed in SkSampleApplication.sln.

### issue-2 (critical, mvc-migration): Global.asax application file has no equivalent on ASP.NET Core

- filePath: SkWebApiLayer/Global.asax
- lineNumber: 1
- description: Global.asax with Inherits=SkWebApiLayer.WebApiApplication is processed only by System.Web/IIS classic hosting, so on .NET 10 the application startup never runs.
- remediation: Delete Global.asax and Global.asax.cs and add Program.cs with WebApplication.CreateBuilder that registers controllers (AddControllers), the Autofac service provider factory, the connection string from appsettings.json, Swagger and the pipeline (UseRouting, MapControllers) taking over what Application_Start did.

### issue-3 (critical, system-web): WebApiApplication derives from System.Web.HttpApplication

- filePath: SkWebApiLayer/Global.asax.cs
- lineNumber: 12
- description: The class inherits System.Web.HttpApplication and imports System.Web.Mvc, System.Web.Optimization and System.Web.Routing, none of which exist on net10.0, so the file does not compile.
- remediation: Remove the class and the System.Web, System.Web.Mvc, System.Web.Optimization and System.Web.Routing usings and put the startup steps in Program.cs.

### issue-4 (high, mvc-migration): AreaRegistration.RegisterAllAreas (System.Web.Mvc)

- filePath: SkWebApiLayer/Global.asax.cs
- lineNumber: 16
- description: AreaRegistration is a System.Web.Mvc type that does not exist in ASP.NET Core, so the call does not compile.
- remediation: Delete the call (the application has no areas) and map controllers with app.MapControllers() in Program.cs.

### issue-5 (high, mvc-migration): GlobalConfiguration.Configure(WebApiConfig.Register) in Application_Start

- filePath: SkWebApiLayer/Global.asax.cs
- lineNumber: 17
- description: GlobalConfiguration and System.Web.Http.HttpConfiguration do not exist in ASP.NET Core, so the registration call does not compile.
- remediation: Replace with builder.Services.AddControllers() and app.MapControllers() in Program.cs and delete the call.

### issue-6 (high, mvc-migration): WebApiConfig.Register takes System.Web.Http.HttpConfiguration

- filePath: SkWebApiLayer/App_Start/WebApiConfig.cs
- lineNumber: 10
- description: HttpConfiguration is a System.Web.Http type that Microsoft.AspNetCore.Mvc does not have, so WebApiConfig does not compile.
- remediation: Delete WebApiConfig.cs and move its two route registrations into Program.cs (attribute routes through MapControllers and the conventional route through MapControllerRoute or attributes).

### issue-7 (high, mvc-migration): config.MapHttpAttributeRoutes

- filePath: SkWebApiLayer/App_Start/WebApiConfig.cs
- lineNumber: 15
- description: MapHttpAttributeRoutes is a System.Web.Http extension absent from ASP.NET Core, where attribute routes are discovered by endpoint routing.
- remediation: Remove the call and call app.MapControllers() in Program.cs so the [Route("api/employee/")] attribute keeps its address.

### issue-8 (high, mvc-migration): Conventional route api/{controller}/{id} via MapHttpRoute

- filePath: SkWebApiLayer/App_Start/WebApiConfig.cs
- lineNumber: 17
- description: Routes.MapHttpRoute and RouteParameter.Optional do not exist on ASP.NET Core, and without the route the address api/Employee/{id} stops answering.
- remediation: Add app.MapControllerRoute(name: "DefaultApi", pattern: "api/{controller}/{id?}") in Program.cs (action-less API routes need the attribute route on the action, which EmployeeController already has) and delete the MapHttpRoute call.

### issue-9 (critical, mvc-migration): EmployeeController derives from System.Web.Http.ApiController

- filePath: SkWebApiLayer/Controllers/EmployeeController.cs
- lineNumber: 13
- description: ApiController does not exist in ASP.NET Core, so the controller does not compile.
- remediation: Change the base class to ControllerBase and add [ApiController]-free attributes as before (keep [Route("api/employee/")] and [HttpGet]) and replace using System.Web.Http and System.Web with Microsoft.AspNetCore.Mvc.

### issue-10 (high, mvc-migration): IHttpActionResult and [FromUri] binding

- filePath: SkWebApiLayer/Controllers/EmployeeController.cs
- lineNumber: 23
- description: IHttpActionResult and FromUriAttribute are System.Web.Http types absent from ASP.NET Core, so the action signature does not compile.
- remediation: Change the return type to IActionResult and [FromUri] to [FromQuery] so query-string names pageSize, pageNo and name stay the same and keep BadRequest, NotFound and Ok (same helper names in ControllerBase).

### issue-11 (medium, breaking-change): Ok(empData) response serialization differs (JSON casing and XML negotiation)

- filePath: SkWebApiLayer/Controllers/EmployeeController.cs
- lineNumber: 37
- description: Web API 2 returns PascalCase JSON (and XML on Accept: application/xml) for EmployeeDataModel, while ASP.NET Core defaults to camelCase System.Text.Json and no XML, so callers reading EmployeedId, EmployeeName, Age and DepartmentName would break.
- remediation: Call AddControllers().AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null) or AddNewtonsoftJson with the default contract resolver in Program.cs and add AddXmlSerializerFormatters() if XML clients exist.

### issue-12 (high, package-compatibility): Autofac.Integration.WebApi (RegisterApiControllers, AutofacWebApiDependencyResolver)

- filePath: SkWebApiLayer/App_Start/AutofacDiBootstrapper.cs
- lineNumber: 6
- description: Autofac.Integration.WebApi works only with System.Web.Http and has no net10.0 build, so RegisterApiControllers and AutofacWebApiDependencyResolver do not compile.
- remediation: Delete AutofacDiBootstrapper.cs and the RegisterApiControllers and AutofacWebApiDependencyResolver lines and in Program.cs use builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory()) with builder.Host.ConfigureContainer<ContainerBuilder>(SetupRegistration.Bootstrap), keeping Autofac itself (controllers get constructor injection from the container with AddControllers().AddControllersAsServices()).

### issue-13 (high, system-web): GlobalConfiguration.Configuration.DependencyResolver

- filePath: SkWebApiLayer/App_Start/AutofacDiBootstrapper.cs
- lineNumber: 25
- description: GlobalConfiguration and HttpConfiguration.DependencyResolver are System.Web.Http APIs that do not exist on ASP.NET Core, so the assignment does not compile.
- remediation: Remove the assignment and plug the container in through the Autofac service provider factory in Program.cs.

### issue-14 (high, system-web): ConfigurationManager.ConnectionStrings read in container setup

- filePath: SkWebApiLayer/App_Start/SetupRegistration.cs
- lineNumber: 19
- description: ASP.NET Core does not read web.config connectionStrings, so ConfigurationManager.ConnectionStrings["SampleAppConnection"] is null and the lookup throws NullReferenceException at startup.
- remediation: Change Bootstrap to take the connection string (from builder.Configuration.GetConnectionString("SampleAppConnection") in Program.cs) and add the ConnectionStrings:SampleAppConnection entry to appsettings.json with the same value, and remove the System.Configuration using; the SQL Server database itself is unchanged.

### issue-15 (medium, mvc-migration): FilterConfig uses System.Web.Mvc GlobalFilterCollection and HandleErrorAttribute

- filePath: SkWebApiLayer/App_Start/FilterConfig.cs
- lineNumber: 8
- description: GlobalFilterCollection and HandleErrorAttribute from System.Web.Mvc do not exist in ASP.NET Core, so the file does not compile (the filter is also never registered).
- remediation: Delete FilterConfig.cs and add app.UseExceptionHandler (or an IExceptionFilter in AddControllers options) in Program.cs if error handling is wanted.

### issue-16 (high, system-web): WebActivatorEx PreApplicationStartMethod for Swagger

- filePath: SkWebApiLayer/App_Start/SwaggerConfig.cs
- lineNumber: 7
- description: WebActivatorEx.PreApplicationStartMethod relies on System.Web pre-start hooks and has no net10.0 build, so the assembly attribute does not compile and would never run.
- remediation: Delete SwaggerConfig.cs and the attribute and register Swagger in Program.cs with builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new OpenApiInfo { Title = "SkWebApiLayer", Version = "v1" })) and app.UseSwagger() and app.UseSwaggerUI().

### issue-17 (high, package-compatibility): Swashbuckle.Core EnableSwagger on GlobalConfiguration.Configuration

- filePath: SkWebApiLayer/App_Start/SwaggerConfig.cs
- lineNumber: 16
- description: Swashbuckle.Core (EnableSwagger, SingleApiVersion) works only on System.Web.Http and has no net10.0 build, so the call does not compile.
- remediation: Remove the call and add the Swashbuckle.AspNetCore package with AddSwaggerGen, UseSwagger and UseSwaggerUI in Program.cs for the same v1 document.

### issue-18 (medium, configuration): web.config entityFramework section is not read on ASP.NET Core

- filePath: SkWebApiLayer/Web.config
- lineNumber: 12
- description: ASP.NET Core does not read web.config, so the entityFramework section (LocalDb default connection factory and SqlProviderServices provider) is ignored and EF6 falls back to its defaults.
- remediation: Delete the configSections and entityFramework elements and add a DbConfiguration class in the DataAccess project (SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance)) since the context always receives an explicit connection string.

### issue-19 (high, configuration): connectionStrings in web.config

- filePath: SkWebApiLayer/Web.config
- lineNumber: 25
- description: ASP.NET Core does not read the connectionStrings section of web.config, so SampleAppConnection is not found at run time.
- remediation: Add appsettings.json with ConnectionStrings:SampleAppConnection holding the same value (and per-environment appsettings.Development.json / appsettings.Production.json replacing the Web.Debug.config and Web.Release.config transforms) and read it through IConfiguration.GetConnectionString; the database is not changed.

### issue-20 (medium, system-web): ApplicationInsightsHttpModule registered in system.web httpModules

- filePath: SkWebApiLayer/Web.config
- lineNumber: 38
- description: ASP.NET Core ignores <httpModules>, and the module type needs System.Web, so Application Insights tracking does not run.
- remediation: Delete the system.web section (compilation, httpRuntime, httpModules) and call builder.Services.AddApplicationInsightsTelemetry() in Program.cs.

### issue-21 (medium, configuration): system.webServer handlers use System.Web.Handlers.TransferRequestHandler

- filePath: SkWebApiLayer/Web.config
- lineNumber: 47
- description: The ExtensionlessUrlHandler entry names a System.Web handler type that is not loadable by the ASP.NET Core Module, so the handler block has no effect and must not be published.
- remediation: Delete the handlers block and the validation element and let the published web.config (generated by dotnet publish) hold the AspNetCoreModuleV2 handler instead.

### issue-22 (medium, system-web): TelemetryCorrelationHttpModule registered in system.webServer modules

- filePath: SkWebApiLayer/Web.config
- lineNumber: 51
- description: The managed module from Microsoft.AspNet.TelemetryCorrelation is an HttpModule on System.Web, which ASP.NET Core never loads.
- remediation: Delete the module entries and rely on the built-in distributed tracing of ASP.NET Core (Activity) with AddApplicationInsightsTelemetry.

### issue-23 (medium, system-web): ApplicationInsightsWebTracking module registered in system.webServer modules

- filePath: SkWebApiLayer/Web.config
- lineNumber: 53
- description: ApplicationInsightsHttpModule is a System.Web HttpModule that ASP.NET Core never loads, so request telemetry stops.
- remediation: Delete the modules block and register AddApplicationInsightsTelemetry in Program.cs with the instrumentation key or connection string moved to appsettings.json.

### issue-24 (critical, package-compatibility): Antlr 3.5.0.2 has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 3
- description: The Antlr package (Antlr3.Runtime) is net40-only and exists only for System.Web.Optimization, so restore fails or loads through the NU1701 fallback.
- remediation: Remove the package and its HintPath reference and the Antlr3.Runtime bindingRedirect from web.config.

### issue-25 (critical, package-compatibility): Autofac.WebApi 3.1.0 has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 5
- description: Autofac.WebApi (for Web API 1) depends on System.Web.Http and has no net10.0 build.
- remediation: Remove the package and use Autofac.Extensions.DependencyInjection with the existing Autofac package.

### issue-26 (critical, package-compatibility): Autofac.WebApi2 4.2.0 has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 6
- description: Autofac.WebApi2 requires System.Web.Http (Web API 2) and has no net10.0 build.
- remediation: Remove the package and add Autofac.Extensions.DependencyInjection as a PackageReference.

### issue-27 (high, package-compatibility): EntityFramework 6.2.0 has only a net45 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 8
- description: EntityFramework 6.2.0 targets net40/net45 only, so on net10.0 it restores through the NU1701 fallback and may fail at run time; 6.5.x targets .NET Standard 2.1.
- remediation: Move to a PackageReference on EntityFramework 6.5.1 (keep EF6, no port to EF Core) and keep the code-first model unchanged.

### issue-28 (critical, package-compatibility): Microsoft.ApplicationInsights.Agent.Intercept 2.4.0 has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 11
- description: The package is net45-only (restores through NU1701 and loads System.Web-based interception).
- remediation: Remove the package and its HintPath reference; Microsoft.ApplicationInsights.AspNetCore replaces it.

### issue-29 (critical, package-compatibility): Microsoft.ApplicationInsights.DependencyCollector 2.5.1 (net45 only)

- filePath: SkWebApiLayer/packages.config
- lineNumber: 12
- description: This version has net45 builds only for the .NET Framework collectors, so it does not restore cleanly for net10.0.
- remediation: Remove the package and its HintPath reference; the Microsoft.ApplicationInsights.AspNetCore package includes dependency collection.

### issue-30 (critical, package-compatibility): Microsoft.ApplicationInsights.PerfCounterCollector 2.5.1 (net45 only)

- filePath: SkWebApiLayer/packages.config
- lineNumber: 13
- description: The Windows performance counter collector in this version has net45 builds only.
- remediation: Remove the package and its HintPath reference; Microsoft.ApplicationInsights.AspNetCore supplies the counters.

### issue-31 (critical, package-compatibility): Microsoft.ApplicationInsights.Web 2.5.1 depends on System.Web

- filePath: SkWebApiLayer/packages.config
- lineNumber: 14
- description: Microsoft.ApplicationInsights.Web is built for System.Web (HttpModule) and has no net10.0 build.
- remediation: Remove the package and its HintPath reference and add Microsoft.ApplicationInsights.AspNetCore with AddApplicationInsightsTelemetry in Program.cs.

### issue-32 (critical, package-compatibility): Microsoft.ApplicationInsights.WindowsServer 2.5.1 (net45 only)

- filePath: SkWebApiLayer/packages.config
- lineNumber: 15
- description: The WindowsServer package is built for the .NET Framework only in this version.
- remediation: Remove the package and its HintPath reference; Microsoft.ApplicationInsights.AspNetCore pulls the current WindowsServer builds.

### issue-33 (critical, package-compatibility): Microsoft.ApplicationInsights.WindowsServer.TelemetryChannel 2.5.1 (net45 only)

- filePath: SkWebApiLayer/packages.config
- lineNumber: 16
- description: The server telemetry channel in this version has net45 builds only.
- remediation: Remove the package and its HintPath reference; Microsoft.ApplicationInsights.AspNetCore supplies the channel.

### issue-34 (critical, package-compatibility): Microsoft.AspNet.Mvc 5.2.4 is replaced by the framework

- filePath: SkWebApiLayer/packages.config
- lineNumber: 17
- description: Microsoft.AspNet.Mvc (System.Web.Mvc) has no net10.0 build; ASP.NET Core MVC is part of the Microsoft.NET.Sdk.Web framework reference.
- remediation: Remove the package and its System.Web.Mvc HintPath reference and use Microsoft.AspNetCore.Mvc from the web SDK.

### issue-35 (critical, package-compatibility): Microsoft.AspNet.Razor 3.2.4 is replaced by the framework

- filePath: SkWebApiLayer/packages.config
- lineNumber: 18
- description: System.Web.Razor has no net10.0 build; Razor is built into ASP.NET Core.
- remediation: Remove the package and its System.Web.Razor HintPath reference.

### issue-36 (critical, package-compatibility): Microsoft.AspNet.TelemetryCorrelation 1.0.0 is System.Web only

- filePath: SkWebApiLayer/packages.config
- lineNumber: 19
- description: The package is a System.Web HttpModule with a net45 build only.
- remediation: Remove the package and its HintPath reference.

### issue-37 (critical, package-compatibility): Microsoft.AspNet.Web.Optimization 1.1.3 (System.Web.Optimization)

- filePath: SkWebApiLayer/packages.config
- lineNumber: 20
- description: System.Web.Optimization has no net10.0 build (the project has no BundleConfig or bundles in use).
- remediation: Remove the package and its HintPath reference and the System.Web.Optimization binding redirect and using.

### issue-38 (critical, package-compatibility): Microsoft.AspNet.WebApi 5.2.4 meta package has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 21
- description: The Web API 2 meta package brings System.Web.Http and has no net10.0 build.
- remediation: Remove the package; ASP.NET Core MVC controllers replace Web API 2.

### issue-39 (critical, package-compatibility): Microsoft.AspNet.WebApi.Client 5.2.4 has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 22
- description: Version 5.2.4 has a net45 build only (System.Net.Http.Formatting), and nothing in the code uses it directly.
- remediation: Remove the package and its System.Net.Http.Formatting HintPath reference and the bindingRedirect.

### issue-40 (critical, package-compatibility): Microsoft.AspNet.WebApi.Core 5.2.4 has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 23
- description: System.Web.Http (ApiController, IHttpActionResult, HttpConfiguration) has no net10.0 build.
- remediation: Remove the package and its System.Web.Http HintPath reference and port the controller to Microsoft.AspNetCore.Mvc.

### issue-41 (critical, package-compatibility): Microsoft.AspNet.WebApi.HelpPage 5.2.4 has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 24
- description: The HelpPage package is a System.Web MVC content package with no net10.0 build.
- remediation: Remove the package; Swagger UI from Swashbuckle.AspNetCore replaces the help page.

### issue-42 (critical, package-compatibility): Microsoft.AspNet.WebApi.WebHost 5.2.4 has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 25
- description: System.Web.Http.WebHost hosts Web API on System.Web and has no net10.0 build.
- remediation: Remove the package and its HintPath reference; Kestrel/ASP.NET Core hosting replaces it.

### issue-43 (critical, package-compatibility): Microsoft.AspNet.WebPages 3.2.4 has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 26
- description: System.Web.WebPages, System.Web.Helpers and WebPages.Razor have no net10.0 build.
- remediation: Remove the package and its System.Web.Helpers, System.Web.WebPages, WebPages.Deployment and WebPages.Razor HintPath references.

### issue-44 (critical, package-compatibility): Microsoft.CodeDom.Providers.DotNetCompilerPlatform 1.0.8 is a build-only package for the old compiler

- filePath: SkWebApiLayer/packages.config
- lineNumber: 27
- description: The package and its props import serve ASP.NET runtime compilation, which does not exist on .NET 10, and the import path breaks the SDK build.
- remediation: Remove the package and the system.codedom section of web.config.

### issue-45 (critical, package-compatibility): Microsoft.Net.Compilers 2.6.1 is a build-only package for the old compiler

- filePath: SkWebApiLayer/packages.config
- lineNumber: 28
- description: The package pins the C# 7.2 compiler and its props import replaces the SDK compiler, which cannot compile for net10.0.
- remediation: Remove the package and its Import and Error lines in the csproj.

### issue-46 (critical, package-compatibility): Microsoft.Web.Infrastructure 1.0.0.0 has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 29
- description: The package is System.Web infrastructure (dynamic module registration) with a net40 build only.
- remediation: Remove the package and its HintPath reference.

### issue-47 (critical, package-compatibility): Swashbuckle 5.6.0 (Web API 2) has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 32
- description: The Swashbuckle meta package installs SwaggerConfig.cs for System.Web.Http and has no net10.0 build.
- remediation: Remove the package and add Swashbuckle.AspNetCore as the PackageReference for the same Swagger documents.

### issue-48 (critical, package-compatibility): Swashbuckle.Core 5.6.0 has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 33
- description: Swashbuckle.Core is net40 and requires System.Web.Http.
- remediation: Remove the package and its HintPath reference and use Swashbuckle.AspNetCore.

### issue-49 (critical, package-compatibility): WebActivatorEx 2.0 has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 35
- description: WebActivatorEx is net40 and relies on System.Web pre-start hooks.
- remediation: Remove the package and its HintPath reference.

### issue-50 (critical, package-compatibility): WebGrease 1.6.0 has no .NET 10 build

- filePath: SkWebApiLayer/packages.config
- lineNumber: 36
- description: WebGrease is a net40 minifier used only by System.Web.Optimization.
- remediation: Remove the package and its HintPath reference and the WebGrease bindingRedirect.

### issue-51 (critical, mvc-migration): DataAccess project is an old-style .NET Framework 4.5.1 project

- filePath: SkSampleDataAccessLayer/SkSampleDataAccessLayer.csproj
- lineNumber: 0
- description: The csproj targets v4.5.1 with HintPath references to net45 assemblies and cannot be built by dotnet build for net10.0 nor referenced from a net10.0 web project.
- remediation: Convert to an SDK-style class library targeting net10.0 with PackageReference EntityFramework 6.5.1 and Autofac, keep the ProjectReference to the Contracts project and set GenerateAssemblyInfo to false (or delete Properties/AssemblyInfo.cs) and remove packages.config and keep App.config out of the build (its entityFramework and connection string are not read).

### issue-52 (high, package-compatibility): EntityFramework 6.2.0 in the DataAccess project has only a net45 build

- filePath: SkSampleDataAccessLayer/packages.config
- lineNumber: 4
- description: EntityFramework 6.2.0 restores through the NU1701 fallback on net10.0 and may fail at run time; 6.5.x targets .NET Standard 2.1.
- remediation: Use PackageReference EntityFramework 6.5.1 and keep SkAppContext, the repositories and the code-first model unchanged (no EF Core port, no schema change).

### issue-53 (high, mvc-migration): Contracts project is an old-style .NET Framework 4.5.1 project

- filePath: SkSampleContractsLayer/SkSampleContractsLayer.csproj
- lineNumber: 0
- description: The csproj targets v4.5.1 and cannot be referenced by the net10.0 projects.
- remediation: Convert to an SDK-style library targeting net10.0 and set GenerateAssemblyInfo to false (or delete Properties/AssemblyInfo.cs) and migrate this leaf project first.

### issue-54 (high, mvc-migration): Test project is an old-style .NET Framework 4.5.1 project with an NUnit packages.config import

- filePath: SkSampleApplicationTests/SkSampleApplicationTests.csproj
- lineNumber: 0
- description: The csproj targets v4.5.1, imports ..\packages\NUnit.3.10.1\build\NUnit.props, and has no test SDK or adapter, so dotnet test cannot discover or run the tests on net10.0.
- remediation: Convert to an SDK-style net10.0 test project with PackageReference NUnit, NUnit3TestAdapter, Microsoft.NET.Test.Sdk and EntityFramework 6.5.1 and System.Configuration.ConfigurationManager (or an IConfiguration) and set GenerateAssemblyInfo to false and remove the packages.config, the NUnit.props import and the EnsureNuGetPackageBuildImports target.

### issue-55 (high, package-compatibility): EntityFramework 6.2.0 in the test project has only a net45 build

- filePath: SkSampleApplicationTests/packages.config
- lineNumber: 4
- description: EntityFramework 6.2.0 restores through the NU1701 fallback on net10.0 and may fail at run time.
- remediation: Use PackageReference EntityFramework 6.5.1 (kept at EF6).

### issue-56 (medium, configuration): Tests read the connection string through ConfigurationManager (EmployeeRepositoryTest)

- filePath: SkSampleApplicationTests/IntegrationTests/EmployeeRepositoryTest.cs
- lineNumber: 21
- description: On .NET the test host does not load the test project's App.config, so ConfigurationManager.ConnectionStrings["SampleAppConnection"] is null and SetUp throws NullReferenceException.
- remediation: Build the connection string from an appsettings.json or an environment variable through ConfigurationBuilder (Microsoft.Extensions.Configuration.Json) and remove the System.Configuration use.

### issue-57 (medium, configuration): Tests read the connection string through ConfigurationManager (DepartmentRepositoryTest)

- filePath: SkSampleApplicationTests/IntegrationTests/DepartmentRepositoryTest.cs
- lineNumber: 21
- description: On .NET the test host does not load the test project's App.config, so ConfigurationManager.ConnectionStrings["SampleAppConnection"] is null and SetUp throws NullReferenceException.
- remediation: Build the connection string from an appsettings.json or an environment variable through ConfigurationBuilder (Microsoft.Extensions.Configuration.Json) and remove the System.Configuration use.

## Dependencies

Incompatible entries: none listed; the packages.config packages that have no net10.0 build are the issues above (issue-24 to issue-50).

Upgradeable:

- Autofac 4.8.1
- Newtonsoft.Json 11.0.1
- NUnit 3.10.1
- System.Diagnostics.DiagnosticSource 4.4.1
- Microsoft.ApplicationInsights 2.5.1

Build-tool analysis: MSBuild classic projects (ToolsVersion 15, packages.config, HintPath references) became SDK-style projects built with dotnet build.

## Transformation summary

- updatesCompleted: 17
- updatesFailed: 2
- filesModified: 27
- successRate: 89
- description: Migrated the four .NET Framework 4.5.1 projects to SDK-style net10.0 projects (Contracts, DataAccess on EntityFramework 6.5.1, the Web API as a Microsoft.NET.Sdk.Web project with Program.cs, Autofac, Swashbuckle.AspNetCore and appsettings.json, and the NUnit tests), ported EmployeeController to ControllerBase at the same route, and deleted the legacy Global.asax, Web.config, App_Start and packages.config files. The solution builds with 0 warnings and 0 errors and every project targets net10.0; the 8 NUnit tests ran and all failed only because the SQL Server database is not reachable here, and the application started with no database and answered its swagger pages.

## Changes made

### Web project converted to an SDK-style Microsoft.NET.Sdk.Web project on net10.0

- filePath: SkWebApiLayer/SkSampleWebApiLayer.csproj (Line 1)
- severity: Critical
- category: mvc-migration
- impact: The web project builds and runs on .NET 10; the Microsoft.Net.Compilers and DotNetCompilerPlatform imports, the WebApplication.targets imports, the IIS Express properties and the EnsureNuGetPackageBuildImports target are gone; GenerateAssemblyInfo is false so Properties/AssemblyInfo.cs does not duplicate attributes; both ProjectReference items are kept.
- issueIds: issue-1
- originalCode: `<TargetFrameworkVersion>v4.5.1</TargetFrameworkVersion> ... <Reference Include="System.Web" />`
- fixedCode: `<Project Sdk="Microsoft.NET.Sdk.Web"><PropertyGroup><TargetFramework>net10.0</TargetFramework><AssemblyName>SkWebApiLayer</AssemblyName><GenerateAssemblyInfo>false</GenerateAssemblyInfo></PropertyGroup>`

### packages.config packages replaced by PackageReference items or by the ASP.NET Core framework

- filePath: SkWebApiLayer/SkSampleWebApiLayer.csproj (Line 10)
- severity: Critical
- category: package-compatibility
- impact: Every System.Web based package (Web API, MVC, Razor, WebPages, Optimization, WebGrease, Antlr, WebActivatorEx, Swashbuckle.Core, Application Insights Web packages, compilers) is removed; Autofac.Extensions.DependencyInjection 10.0.0, Microsoft.AspNetCore.Mvc.NewtonsoftJson 10.0.16, Swashbuckle.AspNetCore 10.3.1 and Microsoft.ApplicationInsights.AspNetCore 3.2.0 are added; EntityFramework 6.5.1 comes through the DataAccess project. The packages.config file is deleted.
- issueIds: issue-24, issue-25, issue-26, issue-27, issue-28, issue-29, issue-30, issue-31, issue-32, issue-33, issue-34, issue-35, issue-36, issue-37, issue-38, issue-39, issue-40, issue-41, issue-42, issue-43, issue-44, issue-45, issue-46, issue-47, issue-48, issue-49, issue-50
- originalCode: `<package id="Microsoft.AspNet.WebApi" version="5.2.4" targetFramework="net451" /> ... <package id="EntityFramework" version="6.2.0" />`
- fixedCode: `<PackageReference Include="Autofac.Extensions.DependencyInjection" Version="10.0.0" /> <PackageReference Include="Swashbuckle.AspNetCore" Version="10.3.1" />`

### Global.asax and WebApiApplication replaced by Program.cs

- filePath: SkWebApiLayer/Program.cs (Line 17)
- severity: Critical
- category: mvc-migration
- impact: Application startup now runs in Program.cs (WebApplication.CreateBuilder, AddControllers, Autofac, Swagger, UseRouting, MapControllers); Global.asax, Global.asax.cs, AreaRegistration.RegisterAllAreas (the application has no areas) and GlobalConfiguration.Configure are deleted.
- issueIds: issue-2, issue-3, issue-4, issue-5
- originalCode: `public class WebApiApplication : System.Web.HttpApplication { Application_Start() { AreaRegistration.RegisterAllAreas(); GlobalConfiguration.Configure(WebApiConfig.Register); AutofacDiBootstrapper.Bootstrap(); } }`
- fixedCode: `var builder = WebApplication.CreateBuilder(args); ... builder.Services.AddControllers().AddControllersAsServices()...; var app = builder.Build(); app.UseRouting(); app.MapControllers(); app.Run();`

### WebApiConfig routes replaced by endpoint routing; the attribute route keeps api/employee

- filePath: SkWebApiLayer/Program.cs (Line 56)
- severity: High
- category: mvc-migration
- impact: app.MapControllers() maps [Route("api/employee/")] to the same address. The conventional route api/{controller}/{id} was never reachable for EmployeeController in Web API 2 (an attribute-routed action is excluded from convention routing) and the controller has no other action, so no MapControllerRoute is added: nothing would be mapped by it. WebApiConfig.cs is deleted.
- issueIds: issue-6, issue-7, issue-8
- originalCode: `config.MapHttpAttributeRoutes(); config.Routes.MapHttpRoute(name: "DefaultApi", routeTemplate: "api/{controller}/{id}", defaults: new { id = RouteParameter.Optional });`
- fixedCode: `app.UseRouting(); app.MapControllers();`

### EmployeeController moved from ApiController to ControllerBase

- filePath: SkWebApiLayer/Controllers/EmployeeController.cs (Line 11)
- severity: Critical
- category: mvc-migration
- impact: Same route api/employee/, same query names (pageSize, pageNo, name), same 400 ("Please check the parameters"), 404 and 200 results.
- issueIds: issue-9, issue-10
- originalCode: `public class EmployeeController : ApiController ... public IHttpActionResult GetEmployeeDataByName([FromUri] PagingModel pagingModel, string name)`
- fixedCode: `public class EmployeeController : ControllerBase ... public IActionResult GetEmployeeDataByName([FromQuery] PagingModel pagingModel, string name)`

### JSON written with Json.NET as declared (PascalCase) and XML negotiation kept

- filePath: SkWebApiLayer/Program.cs (Line 24)
- severity: Medium
- category: breaking-change
- impact: EmployeeDataModel is still written as EmployeedId, EmployeeName, Age, DepartmentName; Accept: application/xml still returns XML (DataContractSerializer, as Web API 2 did).
- issueIds: issue-11
- originalCode: `return Ok(empData);  // Web API 2 default formatters`
- fixedCode: `builder.Services.AddControllers().AddControllersAsServices().AddNewtonsoftJson(options => options.SerializerSettings.ContractResolver = new DefaultContractResolver()).AddXmlDataContractSerializerFormatters();`

### Autofac moved to the ASP.NET Core service provider factory; connection string read from configuration

- filePath: SkWebApiLayer/App_Start/SetupRegistration.cs (Line 12)
- severity: High
- category: package-compatibility
- impact: All registrations (SkAppContext on its connection string, generic BaseRepository, both repositories with PropertiesAutowired, SkAppService) are carried over; controllers are filled by Autofac through AddControllersAsServices; AutofacDiBootstrapper.cs, RegisterApiControllers, AutofacWebApiDependencyResolver and GlobalConfiguration.DependencyResolver are deleted; ConfigurationManager is no longer used.
- issueIds: issue-12, issue-13, issue-14
- originalCode: `.WithParameter("connectName", ConfigurationManager.ConnectionStrings["SampleAppConnection"].ConnectionString);  GlobalConfiguration.Configuration.DependencyResolver = webApiResolver;`
- fixedCode: `.WithParameter("connectName", connectionString);  // Program.cs: builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory()); builder.Host.ConfigureContainer<ContainerBuilder>(...)`

### FilterConfig (System.Web.Mvc HandleErrorAttribute) removed

- filePath: SkWebApiLayer/Program.cs (Line 17)
- severity: Medium
- category: mvc-migration
- impact: FilterConfig.cs is deleted. The old filter was never registered by Application_Start and Web API ignores MVC HandleError, so no exception handler is added and unhandled errors answer 500 as before.
- issueIds: issue-15
- originalCode: `filters.Add(new HandleErrorAttribute());`
- fixedCode: `(deleted; no global filter was ever registered)`

### Swashbuckle.Core / WebActivatorEx replaced by Swashbuckle.AspNetCore at the same addresses

- filePath: SkWebApiLayer/Program.cs (Line 35)
- severity: High
- category: package-compatibility
- impact: The v1 document "SkWebApiLayer" is served at /swagger/docs/v1 and the UI at /swagger/ui, the addresses Swashbuckle.Core used. SwaggerConfig.cs is deleted.
- issueIds: issue-16, issue-17
- originalCode: `[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")] ... GlobalConfiguration.Configuration.EnableSwagger(c => { c.SingleApiVersion("v1", "SkWebApiLayer"); })`
- fixedCode: `builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new OpenApiInfo { Title = "SkWebApiLayer", Version = "v1" })); app.UseSwagger(c => c.RouteTemplate = "swagger/docs/{documentName}"); app.UseSwaggerUI(c => { c.RoutePrefix = "swagger/ui"; c.SwaggerEndpoint("/swagger/docs/v1", "SkWebApiLayer"); });`

### web.config connection string moved to appsettings.json; Web.config and its transforms deleted

- filePath: SkWebApiLayer/appsettings.json (Line 3)
- severity: High
- category: configuration
- impact: ConnectionStrings:SampleAppConnection holds the same value as before and is read with GetConnectionString. Web.config (handlers, validation, codedom and binding redirects included), Web.Debug.config and Web.Release.config (template transforms only) are deleted; the ASP.NET Core Module web.config is generated by dotnet publish.
- issueIds: issue-19, issue-21
- originalCode: `<add name="SampleAppConnection" connectionString="Data Source = SAMAR-KHAN;Initial Catalog=SamApp;Integrated Security=true" providerName="System.Data.SqlClient" />`
- fixedCode: `"ConnectionStrings": { "SampleAppConnection": "Data Source = SAMAR-KHAN;Initial Catalog=SamApp;Integrated Security=true" }`

### Application Insights HTTP modules replaced by Microsoft.ApplicationInsights.AspNetCore

- filePath: SkWebApiLayer/Program.cs (Line 33)
- severity: Medium
- category: system-web
- impact: The httpModules and system.webServer modules entries are gone with Web.config. AddApplicationInsightsTelemetry is registered when ApplicationInsights:ConnectionString or APPLICATIONINSIGHTS_CONNECTION_STRING is set, because the ASP.NET Core SDK throws at start-up without a connection string and the old files held no instrumentation key (start check: 'A connection string was not found').
- issueIds: issue-20, issue-22, issue-23
- originalCode: `<add name="ApplicationInsightsWebTracking" type="Microsoft.ApplicationInsights.Web.ApplicationInsightsHttpModule, Microsoft.AI.Web" />`
- fixedCode: `if (!string.IsNullOrWhiteSpace(builder.Configuration["ApplicationInsights:ConnectionString"]) || ...) { builder.Services.AddApplicationInsightsTelemetry(); }`

### Contracts project converted to an SDK-style net10.0 library

- filePath: SkSampleContractsLayer/SkSampleContractsLayer.csproj (Line 1)
- severity: High
- category: mvc-migration
- impact: The leaf library builds on net10.0 and can be referenced by the other projects.
- issueIds: issue-53
- originalCode: `<TargetFrameworkVersion>v4.5.1</TargetFrameworkVersion>`
- fixedCode: `<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net10.0</TargetFramework><GenerateAssemblyInfo>false</GenerateAssemblyInfo></PropertyGroup></Project>`

### DataAccess project converted to SDK-style net10.0 on EntityFramework 6.5.1 with code-based EF configuration

- filePath: SkSampleDataAccessLayer/SkSampleDataAccessLayer.csproj (Line 1)
- severity: Critical
- category: mvc-migration
- impact: Entity Framework stays EF6 (6.5.1), the model, SkAppContext and the repositories are untouched; SkAppDbConfiguration registers SqlProviderServices for System.Data.SqlClient in place of the entityFramework config section. App.config (entityFramework section and connection string, which ASP.NET Core and the SDK would copy as a .dll.config) and packages.config are deleted.
- issueIds: issue-18, issue-51, issue-52
- originalCode: `<Reference Include="EntityFramework"><HintPath>..\packages\EntityFramework.6.2.0\lib\net45\EntityFramework.dll</HintPath></Reference>`
- fixedCode: `<PackageReference Include="EntityFramework" Version="6.5.1" />  // SkAppDbConfiguration: SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);`

### Test project converted to an SDK-style net10.0 NUnit project

- filePath: SkSampleApplicationTests/SkSampleApplicationTests.csproj (Line 1)
- severity: High
- category: mvc-migration
- impact: NUnit 3.14.0 is kept (all Assert.IsTrue / Assert.Warn calls unchanged) with NUnit3TestAdapter 4.6.0 and Microsoft.NET.Test.Sdk 17.14.1, EntityFramework 6.5.1; the NUnit.props import, EnsureNuGetPackageBuildImports target, packages.config and App.config are deleted.
- issueIds: issue-54, issue-55
- originalCode: `<Import Project="..\packages\NUnit.3.10.1\build\NUnit.props" /> <TargetFrameworkVersion>v4.5.1</TargetFrameworkVersion>`
- fixedCode: `<Project Sdk="Microsoft.NET.Sdk"> ... <PackageReference Include="NUnit" Version="3.14.0" /> <PackageReference Include="NUnit3TestAdapter" Version="4.6.0" /> <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />`

### Tests read the connection string from appsettings.json instead of ConfigurationManager

- filePath: SkSampleApplicationTests/IntegrationTests/EmployeeRepositoryTest.cs (Line 21)
- severity: Medium
- category: configuration
- impact: The tests find the same SampleAppConnection value (appsettings.json is copied next to the test assembly); the repository test code and assertions are unchanged. Same change in DepartmentRepositoryTest.cs line 21.
- issueIds: issue-56, issue-57
- originalCode: `var context = new SkAppContext(ConfigurationManager.ConnectionStrings["SampleAppConnection"].ConnectionString);`
- fixedCode: `var configuration = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory).AddJsonFile("appsettings.json").Build(); var context = new SkAppContext(configuration.GetConnectionString("SampleAppConnection"));`

### Autofac per-request registrations use the ASP.NET Core request scope

- filePath: SkWebApiLayer/App_Start/SetupRegistration.cs (Line 14)
- severity: High
- category: mvc-migration
- impact: Start check showed 'No scope with a tag matching AutofacWebRequest is visible' for InstancePerRequest with the ASP.NET Core integration; InstancePerLifetimeScope gives one instance per request scope, as InstancePerRequest did. After the change the container builds the controller, service and repositories down to SkAppContext.
- issueIds: none
- originalCode: `.InstancePerRequest()`
- fixedCode: `.InstancePerLifetimeScope()`

### favicon.ico still served at /favicon.ico

- filePath: SkWebApiLayer/Program.cs (Line 58)
- severity: Low
- category: mvc-migration
- impact: The old project served favicon.ico from its root; a minimal endpoint serves the same file without adding wwwroot or static file middleware (start check: GET /favicon.ico 200).
- issueIds: none
- originalCode: `<Content Include="favicon.ico" />`
- fixedCode: `app.MapGet("/favicon.ico", (IWebHostEnvironment env) => Results.File(Path.Combine(env.ContentRootPath, "favicon.ico"), "image/x-icon"));`

## Changes not made

### Started with no database: the web application started and answered its pages, data access not exercised

- filePath: SkWebApiLayer/Program.cs (Line 1)
- severity: Medium
- category: runtime
- failureReason: The test run ran 8 tests: 0 passed, 8 failed (see the next entry). The application was started from a throwaway copy with the connection string emptied: last log ends 'start check: running'. GET / answered 404 (the Web API had no root page), GET /swagger/docs/v1 200 (937 bytes, v1 document with /api/employee), GET /swagger/ui/index.html 200, GET /favicon.ico 200. GET /api/employee?name=x answered 500 because the emptied connection string stopped SkAppContext ('The argument nameOrConnectionString cannot be null, empty or contain only white space'); before that, Autofac had built EmployeeController, SkAppService and the repositories, so the wiring works. Not shown here: any answer that reads data (200 with employees, 404 for no rows), the 400 answer, XML output, and Application Insights telemetry (no connection string). The installed runtime is the .NET 10 SDK's; the start used DOTNET_ROLL_FORWARD=Major.
- suggestedApproach: Run the application against the SamApp SQL Server database and call GET /api/employee?name=<name>&pageSize=5&pageNo=1.
- issueIds: none

### Tests need the application's own database: SkSampleApplicationTests (8 run, 0 passed, 8 failed)

- filePath: SkSampleApplicationTests/IntegrationTests/EmployeeRepositoryTest.cs (Line 21)
- severity: Medium
- category: testing
- failureReason: Output line: 'Failed!  - Failed:     8, Passed:     0, Skipped:     0, Total:     8'. Every test fails in the same way: 'System.Data.Entity.Core.EntityException : The underlying provider failed on Open.' caused by 'System.Data.SqlClient.SqlException : A network-related or instance-specific error occurred while establishing a connection to SQL Server' and 'SocketException : Name or service not known' (server SAMAR-KHAN). Failed tests, in EmployeeRepositoryTest and DepartmentRepositoryTest: must_return_one_record_by_name, must_return_one_record_by_id, must_do_paging_by_name, must_do_paging_by_id. The tests are left as they are; what they check after the connection is untested here.
- suggestedApproach: Run dotnet test SkSampleApplicationTests/SkSampleApplicationTests.csproj where the SamApp database on SAMAR-KHAN is reachable (or change ConnectionStrings:SampleAppConnection in the test project's appsettings.json).
- issueIds: none

## Files changed

- Modified: SkSampleContractsLayer/SkSampleContractsLayer.csproj, SkSampleDataAccessLayer/SkSampleDataAccessLayer.csproj, SkSampleApplicationTests/SkSampleApplicationTests.csproj, SkWebApiLayer/SkSampleWebApiLayer.csproj, SkWebApiLayer/Controllers/EmployeeController.cs, SkWebApiLayer/App_Start/SetupRegistration.cs, SkSampleApplicationTests/IntegrationTests/EmployeeRepositoryTest.cs, SkSampleApplicationTests/IntegrationTests/DepartmentRepositoryTest.cs
- Added: SkWebApiLayer/Program.cs, SkWebApiLayer/appsettings.json, SkSampleApplicationTests/appsettings.json, SkSampleDataAccessLayer/DataAccess/SkAppDbConfiguration.cs, M-UPGRADE.md
- Deleted: SkWebApiLayer/Global.asax, SkWebApiLayer/Global.asax.cs, SkWebApiLayer/Web.config, SkWebApiLayer/Web.Debug.config, SkWebApiLayer/Web.Release.config, SkWebApiLayer/packages.config, SkWebApiLayer/App_Start/AutofacDiBootstrapper.cs, SkWebApiLayer/App_Start/FilterConfig.cs, SkWebApiLayer/App_Start/SwaggerConfig.cs, SkWebApiLayer/App_Start/WebApiConfig.cs, SkSampleDataAccessLayer/App.config, SkSampleDataAccessLayer/packages.config, SkSampleApplicationTests/App.config, SkSampleApplicationTests/packages.config

## Build, tests and target

- Compile: dotnet build SkSampleApplication.sln compiled all four projects with 0 warnings and 0 errors.
- Left out of the compile: nothing.
- Tests: SkSampleApplicationTests ran 8 NUnit tests: 0 passed, 8 failed, all with 'The underlying provider failed on Open' / SqlException (the SamApp database on SAMAR-KHAN is not reachable here). No test was changed except where it reads the connection string.
- Start: the web project was started from a throwaway copy with the connection string emptied: running; /swagger/docs/v1, /swagger/ui/index.html and /favicon.ico answered 200, / answered 404 (no root page existed), /api/employee answered 500 only because the connection string was emptied.
- Target: check_target found all 4 projects on net10.0.
- Not run here: anything that reads the database, Application Insights telemetry, XML output.

## After the upgrade

- System.Web.Http ApiController, IHttpActionResult, [FromUri], HttpConfiguration and GlobalConfiguration were replaced by ControllerBase, IActionResult, [FromQuery] and endpoint routing (MapControllers); Autofac.Integration.WebApi by Autofac.Extensions.DependencyInjection; Swashbuckle.Core by Swashbuckle.AspNetCore; WebActivatorEx and the HTTP modules by Program.cs and middleware.
- Autofac InstancePerRequest registrations became InstancePerLifetimeScope, which is one instance per ASP.NET Core request scope.
- JSON is written by Newtonsoft.Json with the default (PascalCase) contract resolver and XML by the DataContractSerializer formatters, to match Web API 2; keep them if API clients depend on those names.
- Swagger is served at /swagger/docs/v1 and /swagger/ui (/swagger/ui/index.html), as with Swashbuckle.Core.
- Set ApplicationInsights:ConnectionString (or APPLICATIONINSIGHTS_CONNECTION_STRING) to switch telemetry on; without it Application Insights is not registered.
- The connection string keeps its old value and Integrated Security: the host must be able to reach SAMAR-KHAN with Windows authentication. EF6 uses System.Data.SqlClient 4.8.6 (its default is no encryption, as before).
- Package versions were checked against nuget.org; Newtonsoft.Json NU1903 advisory warning for Microsoft.AspNetCore.Mvc.NewtonsoftJson 10.0.0 is avoided by using 10.0.16.
- Run the integration tests and GET /api/employee?name=<name> against the real SamApp database before release; this was not possible here.
- The solution file still carries the old C# project type GUIDs; Visual Studio opens SDK-style projects with them, and no change was needed.
