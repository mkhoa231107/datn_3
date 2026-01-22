using HRMS.Infrastructure.Seeders;
using System.Threading.Tasks;

namespace HRMS.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(HRMSDbContext context)
        {
            // context.Database.EnsureCreated(); // Use Migrate instead in production

            await RoleSeeder.SeedAsync(context);
            // await DepartmentSeeder.SeedAsync(context); // Removed
            // await PositionSeeder.SeedAsync(context); // Removed
            await PermissionSeeder.SeedAsync(context);
            await RolePermissionSeeder.SeedAsync(context);
            
            // Seed Admin User and basic roles
            await AdminUserSeeder.SeedAsync(context);
            
            // Seed comprehensive organization structure
            await OrganizationSeeder.SeedAsync(context);
        }
    }
}
