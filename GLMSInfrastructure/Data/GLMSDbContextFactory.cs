using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GLMSInfrastructure.Data
{
    public class GLMSDbContextFactory : IDesignTimeDbContextFactory<GLMSDbContext>
    {
        public GLMSDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<GLMSDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=GLMSDB;Trusted_Connection=True;");

            return new GLMSDbContext(optionsBuilder.Options);
        }
    }
}