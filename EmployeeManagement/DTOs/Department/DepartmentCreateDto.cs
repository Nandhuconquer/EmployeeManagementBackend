namespace EmployeeManagement.DTOs.Department
{
    public class DepartmentCreateDto
    {
        public string DepartmentName { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
    }
}