using EmployeeManagement.DTOs.Employee;

namespace EmployeeManagement.Interfaces
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetAllAsync();
        Task<EmployeeDto?> GetByIdAsync(int id);
        Task<EmployeeDto> CreateAsync(EmployeeCreateDto request);
        Task<bool> UpdateAsync(int id, EmployeeUpdateDto request);
        Task<bool> DeleteAsync(int id);
    }
}
