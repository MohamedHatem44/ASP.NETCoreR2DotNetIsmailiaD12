using Microsoft.EntityFrameworkCore;

namespace CompanySystem.DAL
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        /*------------------------------------------------------------------*/
        public EmployeeRepository(AppDbContext context) : base(context)
        {
        }
        /*------------------------------------------------------------------*/
        public async Task<IEnumerable<Employee>> GetAllWithDepartmentAsync()
        {
            return await _context
                .Employees
                .Include(e => e.Department)
                .AsNoTracking()
                .ToListAsync();
        }
        /*------------------------------------------------------------------*/
        public async Task<Employee?> GetByIdWithDepartmentAsync(int EmployeeId)
        {
            return await _context
                .Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == EmployeeId);
        }
        /*------------------------------------------------------------------*/
    }
}
