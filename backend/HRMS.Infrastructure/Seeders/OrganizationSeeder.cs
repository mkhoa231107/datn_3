using HRMS.Domain.Entities;
using HRMS.Domain.Enums;
using HRMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HRMS.Infrastructure.Seeders
{
    /// <summary>
    /// The Big Seed - Comprehensive organizational data seeder
    /// Creates a realistic company structure with multiple departments and employees
    /// </summary>
    public class OrganizationSeeder
    {
        public static async Task SeedAsync(HRMSDbContext context)
        {
            Console.WriteLine("📋 OrganizationSeeder: Starting...");
            
            // ============================================
            // STEP 1: CREATE ORGANIZATION
            // ============================================
            Console.WriteLine("📋 Step 1: Creating Organization...");
            var organization = await context.Organizations.FirstOrDefaultAsync(o => o.OrganizationCode == "TECHVN");
            if (organization == null)
            {
                organization = new Organization
                {
                    OrganizationName = "Công ty TNHH Công nghệ TechVN",
                    OrganizationCode = "TECHVN",
                    TaxCode = "0123456789",
                    Address = "123 Đường Láng, Q.Đống Đa, Hà Nội",
                    Phone = "024-3333-4444",
                    Email = "contact@techvn.com.vn",
                    Website = "www.techvn.com.vn",
                    IsActive = true
                };
                context.Organizations.Add(organization);
                await context.SaveChangesAsync();
                Console.WriteLine("✅ Organization created successfully");
            }
            else
            {
                Console.WriteLine("ℹ️ Organization already exists, skipping...");
            }

            // ============================================
            // STEP 2: CREATE DEPARTMENTS
            // ============================================
            var departments = new Dictionary<string, Department>();
            
            var deptData = new List<(string Code, string Name, string Desc)>
            {
                ("HR", "Phòng Nhân sự", "Quản lý nhân sự, tuyển dụng, đào tạo"),
                ("ACC", "Phòng Kế toán", "Quản lý tài chính, kế toán, ngân sách"),
                ("SALES", "Phòng Kinh doanh", "Phát triển thị trường, bán hàng, CSKH"),
                ("MKT", "Phòng Marketing", "Marketing, truyền thông, nội dung"),
                ("PRD", "Phòng Sản xuất", "Sản xuất, kho bãi, kiểm soát chất lượng")
            };

            foreach (var (code, name, desc) in deptData)
            {
                if (!await context.Departments.AnyAsync(d => d.DepartmentCode == code))
                {
                    var dept = new Department
                    {
                        DepartmentName = name,
                        DepartmentCode = code,
                        Description = desc,
                        OrganizationId = organization.Id,
                        IsActive = true
                    };
                    context.Departments.Add(dept);
                    departments[code] = dept;
                }
            }
            await context.SaveChangesAsync();
            
            // Reload departments for reference
            foreach (var code in deptData.Select(d => d.Code))
            {
                departments[code] = await context.Departments.FirstAsync(d => d.DepartmentCode == code);
            }

            // ============================================
            // STEP 3: CREATE POSITIONS
            // ============================================
            var positions = new Dictionary<string, Position>();
            
            var positionData = new List<(string DeptCode, string PosCode, string Name, int Level)>
            {
                // Nhân sự
                ("HR", "HR_DIR", "Trưởng phòng Nhân sự", 1),
                ("HR", "HR_MGR", "HR Manager", 2),
                ("HR", "HR_REC", "Chuyên viên Tuyển dụng", 3),
                
                // Kế toán
                ("ACC", "ACC_DIR", "Kế toán trưởng", 1),
                ("ACC", "ACC_MGR", "Trưởng phòng Tài chính", 2),
                ("ACC", "ACC_GEN", "Kế toán tổng hợp", 3),
                
                // Kinh doanh
                ("SALES", "SALES_DIR", "Trưởng phòng Kinh doanh", 1),
                ("SALES", "SALES_LEAD", "Trưởng nhóm Sales", 2),
                ("SALES", "SALES_EXE", "Nhân viên Sales", 3),
                ("SALES", "SALES_CS", "Nhân viên CSKH", 3),
                
                // Marketing
                ("MKT", "MKT_MGR", "Marketing Manager", 1),
                ("MKT", "MKT_LEAD", "Trưởng nhóm Content", 2),
                ("MKT", "MKT_CONTENT", "Content Creator", 3),
                ("MKT", "MKT_DESIGN", "Designer", 3),
                
                // Sản xuất
                ("PRD", "PRD_SPV", "Quản đốc Sản xuất", 1),
                ("PRD", "PRD_WH", "Nhân viên Kho", 3),
                ("PRD", "PRD_OP", "Nhân viên Vận hành", 3),
                ("PRD", "PRD_QC", "Nhân viên QC", 3)
            };

            foreach (var (deptCode, posCode, name, level) in positionData)
            {
                if (!await context.Positions.AnyAsync(p => p.PositionCode == posCode))
                {
                    var pos = new Position
                    {
                        PositionName = name,
                        PositionCode = posCode,
                        Level = level,
                        DepartmentId = departments[deptCode].Id,
                        IsActive = true
                    };
                    context.Positions.Add(pos);
                    positions[posCode] = pos;
                }
            }
            await context.SaveChangesAsync();
            
            // Reload positions
            foreach (var posCode in positionData.Select(p => p.PosCode))
            {
                positions[posCode] = await context.Positions.FirstAsync(p => p.PositionCode == posCode);
            }

            // ============================================
            // STEP 4: ENSURE ROLES EXIST
            // ============================================
            var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Admin");
            var employeeRole = await context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Employee");
            var deptManagerRole = await context.Roles.FirstOrDefaultAsync(r => r.RoleName == "DeptManager");

            // ============================================
            // STEP 5: CREATE EMPLOYEES WITH USER ACCOUNTS
            // ============================================
            var employeeData = new List<(
                string Code, string FullName, string Gender, DateTime DOB, 
                string Phone, string Email, string PosCode, 
                DateTime JoinDate, EmployeeStatus Status, decimal Salary, string Username
            )>
            {
                // Phòng Nhân sự (5 người: 1 quản lý + 4 nhân viên)
                ("NV001", "Nguyễn Văn Hùng", "Nam", new DateTime(1985, 3, 15), "0901234567", "hung.nv@techvn.com", "HR_DIR", new DateTime(2020, 1, 10), EmployeeStatus.Active, 25000000, "hungnv"),
                ("NV002", "Trần Thị Mai", "Nữ", new DateTime(1990, 7, 20), "0901234568", "mai.tt@techvn.com", "HR_MGR", new DateTime(2021, 3, 1), EmployeeStatus.Active, 15000000, "maitt"),
                ("NV003", "Lê Hoàng Anh", "Nữ", new DateTime(1995, 11, 5), "0901234569", "anh.lh@techvn.com", "HR_REC", new DateTime(2022, 6, 15), EmployeeStatus.Active, 12000000, "anhlh"),
                ("NV020", "Ngô Minh Quân", "Nam", new DateTime(1996, 8, 12), "0901234586", "quan.nm@techvn.com", "HR_REC", new DateTime(2023, 2, 1), EmployeeStatus.Active, 11000000, "quannm"),
                ("NV021", "Bùi Thị Hương", "Nữ", new DateTime(1994, 5, 23), "0901234587", "huong.bt@techvn.com", "HR_REC", new DateTime(2022, 9, 10), EmployeeStatus.Active, 11500000, "huongbt"),
                
                // Phòng Kế toán (5 người: 1 quản lý + 4 nhân viên)
                ("NV004", "Phạm Minh Tuấn", "Nam", new DateTime(1983, 5, 8), "0901234570", "tuan.pm@techvn.com", "ACC_DIR", new DateTime(2019, 8, 1), EmployeeStatus.Active, 28000000, "tuanpm"),
                ("NV005", "Hoàng Thị Lan", "Nữ", new DateTime(1988, 9, 12), "0901234571", "lan.ht@techvn.com", "ACC_MGR", new DateTime(2020, 10, 5), EmployeeStatus.Active, 16000000, "lanht"),
                ("NV006", "Vũ Văn Nam", "Nam", new DateTime(1992, 2, 28), "0901234572", "nam.vv@techvn.com", "ACC_GEN", new DateTime(2021, 7, 20), EmployeeStatus.Active, 13000000, "namvv"),
                ("NV022", "Đặng Văn Tùng", "Nam", new DateTime(1993, 4, 17), "0901234588", "tung.dv@techvn.com", "ACC_GEN", new DateTime(2022, 5, 1), EmployeeStatus.Active, 12500000, "tungdv"),
                ("NV023", "Lê Thị Phương", "Nữ", new DateTime(1995, 10, 9), "0901234589", "phuong.lt@techvn.com", "ACC_GEN", new DateTime(2023, 1, 15), EmployeeStatus.Active, 11500000, "phuonglt"),
                
                // Phòng Kinh doanh (6 người: 1 quản lý + 5 nhân viên)
                ("NV007", "Đỗ Thị Hoa", "Nữ", new DateTime(1987, 4, 18), "0901234573", "hoa.dt@techvn.com", "SALES_DIR", new DateTime(2020, 2, 1), EmployeeStatus.Active, 30000000, "hoadt"),
                ("NV008", "Bùi Văn Thắng", "Nam", new DateTime(1991, 8, 25), "0901234574", "thang.bv@techvn.com", "SALES_LEAD", new DateTime(2021, 4, 10), EmployeeStatus.Active, 15000000, "thangbv"),
                ("NV009", "Ngô Thị Linh", "Nữ", new DateTime(1994, 12, 3), "0901234575", "linh.nt@techvn.com", "SALES_EXE", new DateTime(2022, 1, 15), EmployeeStatus.Active, 10000000, "linhnt"),
                ("NV010", "Trương Minh Khoa", "Nam", new DateTime(1996, 6, 30), "0901234576", "khoa.tm@techvn.com", "SALES_EXE", new DateTime(2023, 3, 1), EmployeeStatus.Probation, 9000000, "khoatm"),
                ("NV011", "Đặng Thị Thu", "Nữ", new DateTime(1993, 10, 22), "0901234577", "thu.dt@techvn.com", "SALES_CS", new DateTime(2021, 9, 1), EmployeeStatus.Active, 11000000, "thudt"),
                ("NV024", "Trần Văn Đức", "Nam", new DateTime(1995, 7, 14), "0901234590", "duc.tv@techvn.com", "SALES_EXE", new DateTime(2022, 11, 20), EmployeeStatus.Active, 10500000, "ductv"),
                
                // Phòng Marketing (6 người: 1 quản lý + 5 nhân viên)
                ("NV012", "Lý Văn Phong", "Nam", new DateTime(1989, 1, 14), "0901234578", "phong.lv@techvn.com", "MKT_MGR", new DateTime(2020, 5, 15), EmployeeStatus.Active, 22000000, "phonglv"),
                ("NV013", "Võ Thị Ngọc", "Nữ", new DateTime(1992, 7, 7), "0901234579", "ngoc.vt@techvn.com", "MKT_LEAD", new DateTime(2021, 8, 1), EmployeeStatus.Active, 14000000, "ngocvt"),
                ("NV014", "Phan Văn Duy", "Nam", new DateTime(1995, 3, 19), "0901234580", "duy.pv@techvn.com", "MKT_CONTENT", new DateTime(2022, 2, 10), EmployeeStatus.Active, 11000000, "duypv"),
                ("NV015", "Cao Thị Hằng", "Nữ", new DateTime(1997, 11, 11), "0901234581", "hang.ct@techvn.com", "MKT_DESIGN", new DateTime(2023, 1, 5), EmployeeStatus.Active, 10000000, "hangct"),
                ("NV025", "Hoàng Văn Long", "Nam", new DateTime(1996, 2, 28), "0901234591", "long.hv@techvn.com", "MKT_CONTENT", new DateTime(2022, 8, 15), EmployeeStatus.Active, 10500000, "longhv"),
                ("NV026", "Nguyễn Thị Tâm", "Nữ", new DateTime(1998, 6, 5), "0901234592", "tam.nt@techvn.com", "MKT_DESIGN", new DateTime(2023, 4, 1), EmployeeStatus.Active, 9500000, "tamnt"),
                
                // Phòng Sản xuất (6 người: 1 quản lý + 5 nhân viên)
                ("NV016", "Đinh Văn Cường", "Nam", new DateTime(1986, 2, 9), "0901234582", "cuong.dv@techvn.com", "PRD_SPV", new DateTime(2019, 11, 1), EmployeeStatus.Active, 24000000, "cuongdv"),
                ("NV017", "Mai Văn Tài", "Nam", new DateTime(1990, 5, 16), "0901234583", "tai.mv@techvn.com", "PRD_WH", new DateTime(2020, 12, 15), EmployeeStatus.Active, 12000000, "taimv"),
                ("NV018", "Hồ Văn Sơn", "Nam", new DateTime(1993, 9, 8), "0901234584", "son.hv@techvn.com", "PRD_OP", new DateTime(2021, 6, 20), EmployeeStatus.Active, 11000000, "sonhv"),
                ("NV019", "Dương Thị Hà", "Nữ", new DateTime(1994, 4, 27), "0901234585", "ha.dt@techvn.com", "PRD_QC", new DateTime(2022, 3, 1), EmployeeStatus.Active, 10500000, "hadt"),
                ("NV027", "Phạm Văn Hải", "Nam", new DateTime(1992, 12, 20), "0901234593", "hai.pv@techvn.com", "PRD_OP", new DateTime(2021, 10, 5), EmployeeStatus.Active, 11200000, "haipv"),
                ("NV028", "Trịnh Thị Nga", "Nữ", new DateTime(1995, 3, 8), "0901234594", "nga.tt@techvn.com", "PRD_QC", new DateTime(2022, 7, 18), EmployeeStatus.Active, 10300000, "ngatt")
            };

            foreach (var empData in employeeData)
            {
                if (!await context.Employees.AnyAsync(e => e.EmployeeCode == empData.Code))
                {
                    // Create User account
                    var user = new User
                    {
                        Username = empData.Username,
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"), // Default password
                        Email = empData.Email,
                        FullName = empData.FullName,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };
                    context.Users.Add(user);
                    await context.SaveChangesAsync();

                    // Get position to determine role
                    var position = positions[empData.PosCode];
                    
                    // Assign role based on position level
                    // Level 1 = Department Manager, Others = Employee
                    Role roleToAssign = null;
                    if (position.Level == 1 && deptManagerRole != null)
                    {
                        roleToAssign = deptManagerRole;
                    }
                    else if (employeeRole != null)
                    {
                        roleToAssign = employeeRole;
                    }

                    if (roleToAssign != null)
                    {
                        context.UserRoles.Add(new UserRole
                        {
                            UserId = user.Id,
                            RoleId = roleToAssign.Id,
                            AssignedAt = DateTime.UtcNow
                        });
                        await context.SaveChangesAsync();
                    }

                    // Create Employee
                    var employee = new Employee
                    {
                        EmployeeCode = empData.Code,
                        FullName = empData.FullName,
                        DateOfBirth = empData.DOB,
                        Gender = empData.Gender,
                        Email = empData.Email,
                        Phone = empData.Phone,
                        Address = "Hà Nội, Việt Nam",
                        JoinDate = empData.JoinDate,
                        Status = empData.Status,
                        OrganizationId = organization.Id,
                        DepartmentId = position.DepartmentId,
                        PositionId = position.Id,
                        UserId = user.Id
                    };
                    context.Employees.Add(employee);
                    await context.SaveChangesAsync();

                    // Create Active Contract
                    var contract = new EmployeeContract
                    {
                        EmployeeId = employee.Id,
                        ContractNumber = $"HĐ-{empData.Code}-{DateTime.Now.Year}",
                        ContractType = empData.Status == EmployeeStatus.Probation ? ContractType.Probation : ContractType.Indefinite,
                        StartDate = empData.JoinDate,
                        EndDate = empData.Status == EmployeeStatus.Probation ? empData.JoinDate.AddMonths(2) : null,
                        BasicSalary = empData.Salary,
                        JobDescription = position.PositionName,
                        WorkLocation = "123 Đường Láng, Hà Nội",
                        IsActive = true,
                        SignedBy = "Giám đốc TechVN",
                        SignedDate = empData.JoinDate.AddDays(-1)
                    };
                    context.EmployeeContracts.Add(contract);
                    await context.SaveChangesAsync();

                    // Create Bank Account
                    var bankAccount = new EmployeeBankAccount
                    {
                        EmployeeId = employee.Id,
                        BankName = "Ngân hàng TMCP Vietcombank",
                        BankBranch = "Chi nhánh Hà Nội",
                        AccountNumber = $"0123456789{empData.Code.Substring(2)}",
                        AccountHolderName = empData.FullName.ToUpper(),
                        IsPrimary = true,
                        IsActive = true
                    };
                    context.EmployeeBankAccounts.Add(bankAccount);
                    await context.SaveChangesAsync();

                    // Create Emergency Contact
                    var emergencyContact = new EmployeeEmergencyContact
                    {
                        EmployeeId = employee.Id,
                        ContactName = $"Người thân của {empData.FullName.Split(' ').Last()}",
                        Relationship = "Cha/Mẹ",
                        Phone = $"090{new Random().Next(1000000, 9999999)}",
                        Address = "Hà Nội",
                        IsPrimary = true
                    };
                    context.EmployeeEmergencyContacts.Add(emergencyContact);
                    await context.SaveChangesAsync();
                }
            }

            // ============================================
            // STEP 6: ASSIGN DEPARTMENT MANAGERS
            // ============================================
            var managerAssignments = new Dictionary<string, string>
            {
                { "HR", "NV001" },      // Nguyễn Văn Hùng
                { "ACC", "NV004" },     // Phạm Minh Tuấn
                { "SALES", "NV007" },   // Đỗ Thị Hoa
                { "MKT", "NV012" },     // Lý Văn Phong
                { "PRD", "NV016" }      // Đinh Văn Cường
            };

            foreach (var (deptCode, empCode) in managerAssignments)
            {
                var dept = departments[deptCode];
                var manager = await context.Employees.FirstOrDefaultAsync(e => e.EmployeeCode == empCode);
                if (dept != null && manager != null && dept.ManagerId == null)
                {
                    dept.ManagerId = manager.Id;
                    await context.SaveChangesAsync();
                }
            }

            Console.WriteLine("✅ Organization data seeded successfully!");
        }
    }
}
