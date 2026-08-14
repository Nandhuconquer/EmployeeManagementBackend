namespace EmployeeManagement.DTOs.Department
{
    public class DepartmentDto
    {
        public int Id { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
    }
}