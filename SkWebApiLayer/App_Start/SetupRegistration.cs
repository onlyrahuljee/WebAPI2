using System;
using Autofac;
using SkSampleContractsLayer.Contracts.Interfaces;
using SkSampleDataAccessLayer.DataAccess;
using SkSampleDataAccessLayer.DataAccess.Interfaces;
using SkSampleDataAccessLayer.DataAccess.Repositories;
using SkSampleDataAccessLayer.Implementations;

namespace SkWebApiLayer
{
    public static class SetupRegistration
    {
        internal static void Bootstrap(ContainerBuilder containerBuilder, string connectionString)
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
        }
    }
}