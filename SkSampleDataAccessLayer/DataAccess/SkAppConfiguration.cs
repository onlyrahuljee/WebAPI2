using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.SqlServer;

namespace SkSampleDataAccessLayer.DataAccess
{
    /// <summary>
    /// Code-based Entity Framework 6 configuration. It replaces the entityFramework section of the
    /// old Web.config / App.config files, which ASP.NET Core and the test host no longer read for this.
    /// </summary>
    public class SkAppConfiguration : DbConfiguration
    {
        public SkAppConfiguration()
        {
            SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
            SetDefaultConnectionFactory(new LocalDbConnectionFactory("mssqllocaldb"));
        }
    }
}
