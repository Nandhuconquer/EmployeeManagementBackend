using EmployeeManagement.Data;
using EmployeeManagement.DTOs.Department;
using EmployeeManagement.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly EmployeeDbContext _context;
        public DepartmentService(EmployeeDbContext context)
        {
            _context = context;
        }
        public async Task<List<DepartmentDto>> GetAllAsync()
        {
            return await _context.Departments
                .Select(x => new DepartmentDto
                {
                    Id = x.Id,
                    DepartmentName = x.DepartmentName,
                    IsActive = x.IsActive
                })
                .ToListAsync();
        }

        public async Task<DepartmentDto?> GetByIdAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
                return null;

            return new DepartmentDto
            {
                Id = department.Id,
                DepartmentName = department.DepartmentName,
                IsActive = department.IsActive
            };
        }

        public async Task<DepartmentDto> CreateAsync(DepartmentCreateDto request)
        {
            var department = new Data.Department
            {
                DepartmentName = request.DepartmentName,
                IsActive = request.IsActive
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(department.Id);
        }

        public async Task<bool> UpdateAsync(int id, DepartmentUpdateDto request)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
                return false;

            department.DepartmentName = request.DepartmentName;
            department.IsActive = request.IsActive;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
                return false;

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
