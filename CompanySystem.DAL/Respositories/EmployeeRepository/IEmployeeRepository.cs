namespace CompanySystem.DAL
{
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
        Task<IEnumerable<Employee>> GetAllWithDepartmentAsync();
        Task<Employee?> GetByIdWithDepartmentAsync(int EmployeeId);
    }
}
