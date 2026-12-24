using System.Data.Entity;
using System.Data.Entity.SqlServer;

namespace SkSampleDataAccessLayer.DataAccess
{
    /// <summary>
    /// Code-based Entity Framework 6 configuration. It replaces the entityFramework section of the
    /// old Web.config / App.config files, which are not read on ASP.NET Core.
    /// </summary>
    public class SkAppDbConfiguration : DbConfiguration
    {
        public SkAppDbConfiguration()
        {
            SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
        }
    }
}
