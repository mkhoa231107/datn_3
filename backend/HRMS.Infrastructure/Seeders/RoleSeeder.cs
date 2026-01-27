using HRMS.Domain.Entities;
using HRMS.Domain.Enums;
using HRMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HRMS.Infrastructure.Seeders
{
    public static class RoleSeeder
    {
        public static async Task SeedAsync(HRMSDbContext context)
        {
            if (!await context.Roles.AnyAsync())
            {
                var roles = new List<Role>
                {
                    new Role { RoleName = "Admin", Description = "Administrator - Full system access" },
                    new Role { RoleName = "Employee", Description = "Employee - Access to personal modules" },
                    new Role { RoleName = "DeptManager", Description = "Department Manager - Manage contracts and employees" },
                    new Role { RoleName = "HrAdmin", Description = "HR Administrator - Manage contracts and employees" }
                };

                await context.Roles.AddRangeAsync(roles);
                await context.SaveChangesAsync();
            }
        }
    }
}
