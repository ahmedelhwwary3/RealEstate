using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public static class ConnectionStringProvider
    {
        private static IConfiguration Configuration { get; } = null!;
        public  static string? GetConnectionString()
        {
            return Configuration == null ? new ConfigurationBuilder()
                 .SetBasePath(AppContext.BaseDirectory)
                 .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                 .Build().GetConnectionString("RealEstateDb") :
                 Configuration.GetConnectionString("RealEstateDb");
        }
    }
}
