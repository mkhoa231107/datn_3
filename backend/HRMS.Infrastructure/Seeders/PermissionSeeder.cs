using HRMS.Domain.Entities;
using HRMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HRMS.Infrastructure.Seeders
{
    /// <summary>
    /// Seeds permissions for the HRMS system
    /// Permissions follow the pattern: Resource.Action (e.g., Employee.Read, Employee.Create)
    /// </summary>
    public static class PermissionSeeder
    {
        public static async Task SeedAsync(HRMSDbContext context)
        {
            if (!await context.Permissions.AnyAsync())
            {
                var permissions = new List<Permission>
                {
                    // System Permissions
                    new Permission { PermissionName = "System.Manage", Resource = "System", Action = "Manage", Description = "Full system access" },

                    // User Management Permissions
                    new Permission { PermissionName = "User.Create", Resource = "User", Action = "Create", Description = "Create new user accounts" },
                    new Permission { PermissionName = "User.Read", Resource = "User", Action = "Read", Description = "View user information" },
                    new Permission { PermissionName = "User.Update", Resource = "User", Action = "Update", Description = "Update user information" },
                    new Permission { PermissionName = "User.Delete", Resource = "User", Action = "Delete", Description = "Delete user accounts" },
                };

                await context.Permissions.AddRangeAsync(permissions);
                await context.SaveChangesAsync();
            }
        }
    }
}
