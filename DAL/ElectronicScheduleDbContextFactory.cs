using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DAL
{
    public class ElectronicScheduleDbContextFactory : IDesignTimeDbContextFactory<ElectronicScheduleDbContext>
    {
        public ElectronicScheduleDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ElectronicScheduleDbContext>();
            
            optionsBuilder.UseSqlServer("Server=.;Database=ElectronicScheduleDb;Trusted_Connection=True;Encrypt=False;MultipleActiveResultSets=true");

            return new ElectronicScheduleDbContext(optionsBuilder.Options);
        }
    }
}