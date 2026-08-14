using EmployeeManagement.Data;
using EmployeeManagement.DTOs.Employee;
using EmployeeManagement.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly EmployeeDbContext _context;
        public EmployeeService(EmployeeDbContext context)
        {
            _context = context;
        }
        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            return await _context.Employees
                .Include(x => x.Department)
                .Include(x => x.Role)
                .Select(x => new EmployeeDto
                {
                    Id = x.Id,
                    EmployeeCode = x.EmployeeCode,
                    FullName = x.FullName,
                    Email = x.Email,
                    MobileNo = x.MobileNo,
                    DepartmentId = x.DepartmentId,
                    DepartmentName = x.Department != null ? x.Department.DepartmentName : null,
                    RoleId = x.RoleId,
                    RoleName = x.Role != null ? x.Role.RoleName : null,
                    DateOfJoining = x.DateOfJoining,
                    Salary = x.Salary,
                    IsActive = x.IsActive,
                    CreatedDate = x.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var x = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Role)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (x == null)
                return null;

            return new EmployeeDto
            {
                Id = x.Id,
                EmployeeCode = x.EmployeeCode,
                FullName = x.FullName,
                Email = x.Email,
                MobileNo = x.MobileNo,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.Department != null ? x.Department.DepartmentName : null,
                RoleId = x.RoleId,
                RoleName = x.Role != null ? x.Role.RoleName : null,
                DateOfJoining = x.DateOfJoining,
                Salary = x.Salary,
                IsActive = x.IsActive,
                CreatedDate = x.CreatedDate
            };
        }

        public async Task<EmployeeDto> CreateAsync(EmployeeCreateDto request)
        {
            var employee = new Data.Employee
            {
                EmployeeCode = request.EmployeeCode,
                FullName = request.FullName,
                Email = request.Email,
                MobileNo = request.MobileNo,
                DepartmentId = request.DepartmentId,
                RoleId = request.RoleId,
                DateOfJoining = request.DateOfJoining,
                Salary = request.Salary,
                IsActive = request.IsActive,
                CreatedDate = DateTime.Now
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(employee.Id);
        }

        public async Task<bool> UpdateAsync(int id, EmployeeUpdateDto request)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return false;

            employee.EmployeeCode = request.EmployeeCode;
            employee.FullName = request.FullName;
            employee.Email = request.Email;
            employee.MobileNo = request.MobileNo;
            employee.DepartmentId = request.DepartmentId;
            employee.RoleId = request.RoleId;
            employee.DateOfJoining = request.DateOfJoining;
            employee.Salary = request.Salary;
            employee.IsActive = request.IsActive;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
