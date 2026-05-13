namespace CompanySystem.BLL
{
    public class EmployeeReadDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
        public string? Department { get; set; }
    }
}
