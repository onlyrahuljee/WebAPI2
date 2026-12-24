# M-Upgrade Record — Webapp2 (SkSampleApplication)

## Job
- Application: webapp2 (SkSampleApplication)
- Component: webapp2
- Stack: ASP.NET Web API 2 (net451, .NET Framework 4.5.1) — 4 projects
- Build tool: MSBuild (old-style csproj) → dotnet build (SDK-style)
- Current version: 4.5.1
- Target version: 10.0 (ASP.NET Core on .NET 10)

## Analysis summary
- totalIssues: 30 — critical: 12, high: 8, medium: 2, low: 8
- estimatedEffort: 12-18 hours — migrationComplexity: Medium
- deprecatedApisFound: 20, breakingChanges: 23, compatibilityScore: 20
- Project type: webapi; viewsFound: 0; controllersFound: 1

## Analysis issues
All 30 issues were settled (see fixedUpdates in the transformation report). Summary:

| id | severity | category | title | filePath | lineNumber |
|---|---|---|---|---|---|
| issue-1 | critical | project-configuration | Web project is an old-style net451 ASP.NET Web API 2 project | SkWebApiLayer/SkSampleWebApiLayer.csproj | 20 |
| issue-2 | high | project-configuration | Data access project is an old-style net451 class library | SkSampleDataAccessLayer/SkSampleDataAccessLayer.csproj | 15 |
| issue-3 | high | project-configuration | Contracts project is an old-style net451 class library | SkSampleContractsLayer/SkSampleContractsLayer.csproj | 15 |
| issue-4 | high | project-configuration | Test project is an old-style net451 project with an NUnit.props import | SkSampleApplicationTests/SkSampleApplicationTests.csproj | 14 |
| issue-5 | medium | project-configuration | Solution file references old-style projects | SkSampleApplication.sln | 0 |
| issue-6 | critical | package-compatibility | Web project packages.config lists packages with no build for the target | SkWebApiLayer/packages.config | 0 |
| issue-7 | critical | package-compatibility | Data access packages.config: EF 6.2.0 (net45 only) and Autofac 4.8.1 | SkSampleDataAccessLayer/packages.config | 0 |
| issue-8 | high | package-compatibility | Test project packages.config: EF 6.2.0, NUnit 3.10.1, Autofac 4.8.1 | SkSampleApplicationTests/packages.config | 0 |
| issue-9 | critical | configuration | Web.config: ASP.NET sections are inert on .NET 10 | SkWebApiLayer/Web.config | 0 |
| issue-10 | critical | configuration | Data access App.config: entityFramework section and connection string reference | SkSampleDataAccessLayer/App.config | 0 |
| issue-11 | high | configuration | Test project App.config: entityFramework and connection string | SkSampleApplicationTests/App.config | 0 |
| issue-12 | critical | project-structure | Global.asax is replaced by Program.cs | SkWebApiLayer/Global.asax | 1 |
| issue-13 | critical | project-structure | Global.asax.cs Application_Start becomes Program.cs | SkWebApiLayer/Global.asax.cs | 14 |
| issue-14 | critical | api-migration | Web API 2 route configuration is not on the target | SkWebApiLayer/App_Start/WebApiConfig.cs | 17 |
| issue-15 | critical | dependency-injection | Autofac Web API resolver is not on the target | SkWebApiLayer/App_Start/AutofacDiBootstrapper.cs | 24 |
| issue-16 | critical | dependency-injection | SetupRegistration: InstancePerRequest and ConfigurationManager are not on the target | SkWebApiLayer/App_Start/SetupRegistration.cs | 19 |
| issue-17 | medium | api-migration | FilterConfig registers a System.Web.Mvc global filter in a Web API app | SkWebApiLayer/App_Start/FilterConfig.cs | 10 |
| issue-18 | high | api-migration | Swashbuckle 5.6 with WebActivatorEx is not on the target | SkWebApiLayer/App_Start/SwaggerConfig.cs | 6 |
| issue-19 | critical | api-migration | EmployeeController derives from ApiController and returns IHttpActionResult | SkWebApiLayer/Controllers/EmployeeController.cs | 13 |
| issue-20 | low | api-migration | PagingModel carries a System.Web using | SkWebApiLayer/Controllers/Filters/PagingModel.cs | 4 |
| issue-21 | critical | data-access | SkAppContext depends on the web.config entityFramework section | SkSampleDataAccessLayer/DataAccess/SkAppContext.cs | 8 |
| issue-22 | low | configuration | Web.Debug.config is an old xdt transform | SkWebApiLayer/Web.Debug.config | 0 |
| issue-23 | low | configuration | Web.Release.config is an old xdt transform | SkWebApiLayer/Web.Release.config | 0 |
| issue-24 | low | static-files | favicon.ico is served only from wwwroot | SkWebApiLayer/favicon.ico | 0 |
| issue-25 | low | project-configuration | AssemblyInfo.cs duplicates SDK-style assembly attributes (web) | SkWebApiLayer/Properties/AssemblyInfo.cs | 0 |
| issue-26 | low | project-configuration | AssemblyInfo.cs duplicates SDK-style assembly attributes (data access) | SkSampleDataAccessLayer/Properties/AssemblyInfo.cs | 0 |
| issue-27 | low | project-configuration | AssemblyInfo.cs duplicates SDK-style assembly attributes (contracts) | SkSampleContractsLayer/Properties/AssemblyInfo.cs | 0 |
| issue-28 | low | project-configuration | AssemblyInfo.cs duplicates SDK-style assembly attributes (tests) | SkSampleApplicationTests/Properties/AssemblyInfo.cs | 0 |
| issue-29 | high | testing | DepartmentRepositoryTest reads the connection string through ConfigurationManager | SkSampleApplicationTests/IntegrationTests/DepartmentRepositoryTest.cs | 21 |
| issue-30 | high | testing | EmployeeRepositoryTest reads the connection string through ConfigurationManager | SkSampleApplicationTests/IntegrationTests/EmployeeRepositoryTest.cs | 21 |

## Dependencies
- Drop (no .NET 10 or netstandard2.0 build): Microsoft.AspNet.Mvc/Razor/WebPages/Web.Optimization/TelemetryCorrelation/Web.Infrastructure/WebGrease/Antlr, Antlr, Microsoft.ApplicationInsights.* (net45 only), Swashbuckle 5.6.0 (abandoned), WebActivatorEx, Autofac.WebApi/Autofac.WebApi2, Microsoft.Net.Compilers/Microsoft.CodeDom.Providers.DotNetCompilerPlatform (build-only tooling), System.Diagnostics.DiagnosticSource (framework-provided), jQuery/bootstrap/Modernizr client packages (no views/bundles in this API — no static client assets to port; swagger UI is served by Swashbuckle.AspNetCore).
- Keep/upgrade: EntityFramework 6.5.x (6.5.1), Autofac (netstandard2.0-supporting 8.1.0) + Autofac.Extensions.DependencyInjection (10.0.0), Newtonsoft.Json 13.0.4 via AddNewtonsoftJson (PascalCase preserved), Swashbuckle.AspNetCore 10.3.1, Microsoft.NET.Test.Sdk 17.14.1, NUnit 3.14.0 + NUnit3TestAdapter 4.6.0, Microsoft.Extensions.Configuration.Json 10.0.0 (tests).
- Build tool: MSBuild (old-style, .sln + .csproj with HintPaths/NUnit.props) → SDK-style projects built with dotnet build / dotnet test.

## Transformation summary
- updatesCompleted: 22, updatesFailed: 2 (test suite + API served-page check are environment-limited), filesModified: 34, successRate: 92%
- Description: The four projects were rewritten as SDK-style net10.0 projects (Microsoft.NET.Sdk.Web for the API, Microsoft.NET.Sdk for libraries and tests), the solution was regenerated with the same GUIDs, and the ASP.NET Web API 2 plumbing was migrated to ASP.NET Core: Program.cs replaces Global.asax/App_Start, appsettings.json replaces web.config, EF6 6.5.1 stays on the data layer with a code-based DbConfiguration, Autofac registrations were kept with InstancePerLifetimeScope through the Autofac.Extensions.DependencyInjection adapter, Swashbuckle.AspNetCore serves the same v1 swagger UI, and the controller keeps its route, action name, parameter names and Ok/BadRequest/NotFound flow with [FromQuery] and PascalCase serialization.
- 8 integration tests were run; 0 passed, 8 failed — every failure is a network error (server SAMAR-KHAN unreachable: SocketException "Name or service not known" / SqlException "server was not found or was not accessible"). The tests need a live database, so they cannot pass in this environment.
- Start check: the app started from a throwaway copy with all connection strings emptied; /swagger → 301 → /swagger/v1/swagger.json → 200 (937 bytes), the swagger UI loads; / and /Account/Login → 404 (this is an API-only app with no MVC pages — the old app served no such routes); /api/employee/ → 500 whose only cause is the empty connection string (SkAppContext constructor requires a connection string) — expected with no database.

## Changes not made (environment-limited)
- The 8 integration tests cannot pass here (live SQL Server SAMAR-KHAN unreachable). No test was skipped, weakened or edited to get a green build; failures are reported as-is.
- The /api/employee/ page cannot answer 200 here (needs the database).

## Files changed (paths relative to repo root)
Changed: SkSampleApplication.sln, SkSampleApplicationTests/SkSampleApplicationTests.csproj, SkSampleApplicationTests/IntegrationTests/DepartmentRepositoryTest.cs, SkSampleApplicationTests/IntegrationTests/EmployeeRepositoryTest.cs, SkSampleContractsLayer/SkSampleContractsLayer.csproj, SkSampleDataAccessLayer/SkSampleDataAccessLayer.csproj, SkSampleDataAccessLayer/DataAccess/SkAppContext.cs, SkWebApiLayer/SkSampleWebApiLayer.csproj, SkWebApiLayer/Controllers/EmployeeController.cs, SkWebApiLayer/Controllers/Filters/PagingModel.cs, SkWebApiLayer/appsettings.json (new), SkWebApiLayer/Program.cs (new), SkWebApiLayer/wwwroot/favicon.ico (new)
Deleted: Global.asax, Global.asax.cs, Web.config, Web.Debug.config, Web.Release.config, packages.config x3, App.config x2, App_Start/* (WebApiConfig.cs, AutofacDiBootstrapper.cs, SetupRegistration.cs, SwaggerConfig.cs, FilterConfig.cs), Properties/AssemblyInfo.cs x4, root favicon.ico + empty App_Start/Properties dirs
Listed: README.md (unchanged), all .cs source files other than the four above (unchanged)

## Build, tests and target
- dotnet build (solution): succeeded, 0 errors, all 4 projects net10.0.
- dotnet test: 8 tests ran, 0 passed, 8 failed — database unavailable (environment), not a code defect.
- Start check: ran, did not fail for the code reasons (see Transformation summary).
- check_target: 4 projects read, none older than .NET 10.0.

## After the upgrade — post-upgrade notes
- Keep EF6 6.5.x; the one deliberately kept design choice is the connection string passed to SkAppContext through the new configuration (IConfiguration / appsettings.json), not a config file.
- The Autofac integration uses the supported pattern for .NET 10 (builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory(...))), since Autofac.Extensions.DependencyInjection 10.0.0 is for pre-ASP.NET 3.0 hosting. InstancePerRequest was mapped to InstancePerLifetimeScope.
- Newtonsoft.Json is kept via AddNewtonsoftJson with UseMemberCasing so PascalCase property names (the API's declared contract) are unchanged.
- Swashbuckle.AspNetCore replaces Swashbuckle 5.6 + WebActivatorEx; the same "v1" document and "SkWebApiLayer" title are kept, and the swagger UI assets are served from the package (no wwwroot copies needed).
- favicon.ico now lives in wwwroot/ and is served by UseStaticFiles.
- Do NOT add a stand-in database; the tests were kept pointed at the real SampleAppConnection string and were not weakened.
