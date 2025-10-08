using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AutoTallerManager.Infrastructure.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AutoTallerDbContext>
    {
        public AutoTallerDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AutoTallerDbContext>();
            
            // SQL Server - LocalDB (viene con Visual Studio)
            var connectionString = "Server=(localdb)\\mssqllocaldb;Database=AutoTallerManager;Trusted_Connection=true;TrustServerCertificate=true;";
            
            optionsBuilder.UseSqlServer(connectionString);
            
            return new AutoTallerDbContext(optionsBuilder.Options);
        }
    }
}