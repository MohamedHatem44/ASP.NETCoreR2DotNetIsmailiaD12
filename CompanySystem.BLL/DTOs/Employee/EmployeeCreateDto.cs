namespace CompanySystem.BLL
{
    public class EmployeeCreateDto
    {
        /*------------------------------------------------------------------*/
        public required string Name { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
        /*------------------------------------------------------------------*/
    }
}
