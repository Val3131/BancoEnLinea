using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace BancoEnLinea.DA.Config
{
    public class BancoContextFactory : IDesignTimeDbContextFactory<BancoContext>
    {
        public BancoContext CreateDbContext(string[] args)
        {
            var basePath = Path.Combine(Directory.GetCurrentDirectory(), "..\\BancoEnLinea.API");

            if (!Directory.Exists(basePath))
            {
                basePath = Path.Combine(Directory.GetCurrentDirectory(), "BancoEnLinea.API");

                if (!Directory.Exists(basePath))
                {
                    basePath = Path.Combine(Directory.GetCurrentDirectory(), "..\\..\\..\\BancoEnLinea.API");
                }
            }

            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var builder = new DbContextOptionsBuilder<BancoContext>();
            builder.UseSqlServer(connectionString);

            return new BancoContext(builder.Options);
        }
    }
}