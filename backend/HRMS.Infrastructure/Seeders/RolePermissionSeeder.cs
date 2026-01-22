using HRMS.Domain.Entities;
using HRMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HRMS.Infrastructure.Seeders
{
    public static class RolePermissionSeeder
    {
        public static async Task SeedAsync(HRMSDbContext context)
        {
            if (!await context.RolePermissions.AnyAsync())
            {
                var roles = await context.Roles.ToListAsync();
                var permissions = await context.Permissions.ToListAsync();

                var rolePermissions = new System.Collections.Generic.List<RolePermission>();

                // Admin gets ALL permissions
                var adminRole = roles.FirstOrDefault(r => r.RoleName == "Admin");
                if (adminRole != null)
                {
                    foreach (var permission in permissions)
                    {
                        rolePermissions.Add(new RolePermission
                        {
                            RoleId = adminRole.Id,
                            PermissionId = permission.Id,
                            GrantedAt = DateTime.UtcNow
                        });
                    }
                }

                // Employee gets basic permissions
                var employeeRole = roles.FirstOrDefault(r => r.RoleName == "Employee");
                if (employeeRole != null)
                {
                    var employeePermissions = permissions.Where(p => 
                        p.PermissionName == "User.Read"
                    ).ToList();

                    foreach (var permission in employeePermissions)
                    {
                         rolePermissions.Add(new RolePermission
                        {
                            RoleId = employeeRole.Id,
                            PermissionId = permission.Id,
                            GrantedAt = DateTime.UtcNow
                        });
                    }
                }

                if (rolePermissions.Any())
                {
                    await context.RolePermissions.AddRangeAsync(rolePermissions);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
