namespace EmployeeManagement.DTOs.Department
{
    public class DepartmentUpdateDto
    {
        public string DepartmentName { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
    }
}