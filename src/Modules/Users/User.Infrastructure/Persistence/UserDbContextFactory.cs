using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Users.Infrastructure.Persistence
{
    public class UserDbContextFactory : IDesignTimeDbContextFactory<UserDbContext>
    {
        public UserDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<UserDbContext>();

            // Replace with your actual connection string
            optionsBuilder.UseSqlServer("Server=.;User Id=sa;Password=sa123456;Database=InventoryManagementUsers;");

            return new UserDbContext(optionsBuilder.Options);
        }
    }
}
