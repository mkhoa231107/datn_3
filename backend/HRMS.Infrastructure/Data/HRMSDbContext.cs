using HRMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using HRMS.Domain.Enums;

namespace HRMS.Infrastructure.Data
{
    public class HRMSDbContext : DbContext
    {
        public HRMSDbContext(DbContextOptions<HRMSDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        
        // Organization & Employee Management
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeContract> EmployeeContracts { get; set; }
        public DbSet<EmployeeBankAccount> EmployeeBankAccounts { get; set; }
        public DbSet<EmployeeEmergencyContact> EmployeeEmergencyContacts { get; set; }
        public DbSet<JobAssignment> JobAssignments { get; set; }
        public DbSet<TaskUpdate> TaskUpdates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // ============================================
            // AUTH MODULE CONFIGURATIONS
            // ============================================
            
            // UserRole composite key
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });
            
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId);
            
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId);

            // RolePermission composite key
            modelBuilder.Entity<RolePermission>()
                .HasKey(rp => new { rp.RoleId, rp.PermissionId });
            
            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId);
            
            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId);
            
            // ============================================
            // ORGANIZATION MODULE CONFIGURATIONS
            // ============================================
            
            // Department: Self-referencing for multi-level hierarchy
            modelBuilder.Entity<Department>()
                .HasOne(d => d.ParentDepartment)
                .WithMany(d => d.SubDepartments)
                .HasForeignKey(d => d.ParentDepartmentId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete
            
            // Department: Manager relationship
            modelBuilder.Entity<Department>()
                .HasOne(d => d.Manager)
                .WithMany(e => e.ManagedDepartments)
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Department: Organization relationship
            modelBuilder.Entity<Department>()
                .HasOne(d => d.Organization)
                .WithMany(o => o.Departments)
                .HasForeignKey(d => d.OrganizationId);
            
            // Department: Unique code within organization
            modelBuilder.Entity<Department>()
                .HasIndex(d => new { d.OrganizationId, d.DepartmentCode })
                .IsUnique();
            
            // Position: Department relationship
            modelBuilder.Entity<Position>()
                .HasOne(p => p.Department)
                .WithMany(d => d.Positions)
                .HasForeignKey(p => p.DepartmentId);
            
            // Position: Unique code within department
            modelBuilder.Entity<Position>()
                .HasIndex(p => new { p.DepartmentId, p.PositionCode })
                .IsUnique();
            
            // Employee: Organization relationship
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Organization)
                .WithMany(o => o.Employees)
                .HasForeignKey(e => e.OrganizationId);
            
            // Employee: Department relationship
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Employee: Position relationship
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Position)
                .WithMany(p => p.Employees)
                .HasForeignKey(e => e.PositionId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Employee: Manager (self-referencing)
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Manager)
                .WithMany(e => e.Subordinates)
                .HasForeignKey(e => e.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Employee: User account (1:1)
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.User)
                .WithOne(u => u.Employee)
                .HasForeignKey<Employee>(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Employee: Unique employee code
            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.EmployeeCode)
                .IsUnique();
            
            // EmployeeContract: Employee relationship
            modelBuilder.Entity<EmployeeContract>()
                .HasOne(ec => ec.Employee)
                .WithMany(e => e.Contracts)
                .HasForeignKey(ec => ec.EmployeeId);

            modelBuilder.Entity<EmployeeContract>()
                .Property(ec => ec.BasicSalary)
                .HasColumnType("decimal(18,2)");
            
            // EmployeeBankAccount: Employee relationship
            modelBuilder.Entity<EmployeeBankAccount>()
                .HasOne(eba => eba.Employee)
                .WithMany(e => e.BankAccounts)
                .HasForeignKey(eba => eba.EmployeeId);
            
            // EmployeeEmergencyContact: Employee relationship
            modelBuilder.Entity<EmployeeEmergencyContact>()
                .HasOne(eec => eec.Employee)
                .WithMany(e => e.EmergencyContacts)
                .HasForeignKey(eec => eec.EmployeeId);

            // JobAssignment configurations
            modelBuilder.Entity<JobAssignment>()
                .HasOne(ja => ja.Employee)
                .WithMany()
                .HasForeignKey(ja => ja.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<JobAssignment>()
                .HasOne(ja => ja.Manager)
                .WithMany()
                .HasForeignKey(ja => ja.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskUpdate>()
                .HasOne(tu => tu.JobAssignment)
                .WithMany(ja => ja.Updates)
                .HasForeignKey(tu => tu.JobAssignmentId);
        }
    }
}
