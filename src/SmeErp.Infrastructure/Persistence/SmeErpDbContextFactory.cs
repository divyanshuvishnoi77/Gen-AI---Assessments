using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SmeErp.Infrastructure.Persistence;

public class SmeErpDbContextFactory : IDesignTimeDbContextFactory<SmeErpDbContext>
{
    public SmeErpDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SmeErpDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\mssqllocaldb;Database=SmeErp_Dev;Trusted_Connection=True;MultipleActiveResultSets=true");
        return new SmeErpDbContext(optionsBuilder.Options, new DesignTimeCurrentUserService());
    }
}