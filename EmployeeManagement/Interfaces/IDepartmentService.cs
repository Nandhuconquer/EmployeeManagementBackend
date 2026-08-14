using EmployeeManagement.DTOs.Department;

namespace EmployeeManagement.Interfaces
{
    public interface IDepartmentService
    {
        Task<List<DepartmentDto>> GetAllAsync();
        Task<DepartmentDto?> GetByIdAsync(int id);
        Task<DepartmentDto> CreateAsync(DepartmentCreateDto request);
        Task<bool> UpdateAsync(int id, DepartmentUpdateDto request);
        Task<bool> DeleteAsync(int id);
    }
}
