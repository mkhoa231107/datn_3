using HRMS.Domain.Entities;
using HRMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HRMS.Infrastructure.Seeders
{
    public class AdminUserSeeder
    {
        public static async Task SeedAsync(HRMSDbContext context)
        {
            // 1. Seed Admin User
            var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Admin");
            var adminUser = await context.Users.FirstOrDefaultAsync(u => u.Username == "admin");

            if (adminUser == null && adminRole != null)
            {
                adminUser = new User
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Email = "admin@hrms.local",
                    FullName = "System Administrator",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                context.Users.Add(adminUser);
                await context.SaveChangesAsync();

                context.UserRoles.Add(new UserRole { UserId = adminUser.Id, RoleId = adminRole.Id });
                await context.SaveChangesAsync();
            }

            // 2. Seed Employee Users
            var employeeRole = await context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Employee");
            
            var employeeAccounts = new List<(string Username, string FullName, string Email)>
            {
                ("nhanvien1", "Nguyễn Văn An", "nhanvien1@hrms.local"),
                ("nhanvien2", "Trần Thị Bình", "nhanvien2@hrms.local"),
                ("nhanvien3", "Lê Văn Cường", "nhanvien3@hrms.local")
            };

            foreach (var (username, fullName, email) in employeeAccounts)
            {
                if (!await context.Users.AnyAsync(u => u.Username == username) && employeeRole != null)
                {
                    var user = new User
                    {
                        Username = username,
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                        Email = email,
                        FullName = fullName,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };

                    context.Users.Add(user);
                    await context.SaveChangesAsync();

                    context.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = employeeRole.Id });
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
