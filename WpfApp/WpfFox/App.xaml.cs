using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SchoolModel.DataSourse;
using SchoolModel.UnitOfWork;
using System.IO;
using System.Windows;

namespace WpfFox
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IUnitOfWork EFUnitOfWork { get; private set; }

        public App()
        {
            var optionsBuilder = new DbContextOptionsBuilder<SchoolContext>();
            var options = optionsBuilder.UseSqlServer(GetConnectionString(), b => b.MigrationsAssembly("SchoolApp")).Options;
            App.EFUnitOfWork = new EFUnitOfWork(new SchoolContext(options));
        }

        private string GetConnectionString()
        {
            var builder = new ConfigurationBuilder();
            builder.SetBasePath(Directory.GetCurrentDirectory());
            builder.AddJsonFile("appsettings.json");
            var config = builder.Build();
            string connectionString = config.GetConnectionString("DefaultConnection");

            return connectionString;
        }
    }
}
