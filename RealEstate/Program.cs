using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;

namespace RealEstate
{
    internal static class Program
    {
        public static IConfiguration Configuration { get; private set; } = null!;
        public static IServiceProvider ServiceProvider { get; private set; } = null!;
        private static void ConfigureAppSettings()
        {
            Configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ConfigureServices();
            ConfigureAppSettings();
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form());
        }
        private static void ConfigureServices()
        {
            var services = new ServiceCollection();

            services.AddDbContext<RealEstateDbContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("RealEstateDb"))
                    .LogTo(Console.WriteLine)
                    .EnableSensitiveDataLogging());

            //Settings are setup for 1 time over the application lifetime, so we can use singleton for them 
             
            //services.AddSingleton<IUserRepository, UserRepository>(); 
            //services.AddTransient<frmOpenCashSession>(); 

            ServiceProvider = services.BuildServiceProvider();
        }
    }
}