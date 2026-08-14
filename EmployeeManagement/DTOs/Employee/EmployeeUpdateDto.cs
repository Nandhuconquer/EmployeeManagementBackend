namespace EmployeeManagement.DTOs.Employee
{
    public class EmployeeUpdateDto
    {
        public string EmployeeCode { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string MobileNo { get; set; }
        public int? DepartmentId { get; set; }
        public int? RoleId { get; set; }
        public DateOnly? DateOfJoining { get; set; }
        public decimal? Salary { get; set; }
        public bool? IsActive { get; set; }
    }
}
