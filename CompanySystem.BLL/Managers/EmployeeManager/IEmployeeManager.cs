using CompanySystem.Common;

namespace CompanySystem.BLL
{
    public interface IEmployeeManager
    {
        /*------------------------------------------------------------------*/
        // Get All Employees
        Task<GeneralResult<IEnumerable<EmployeeReadDto>>> GetAllEmployeesAsync();
        /*------------------------------------------------------------------*/
        // Get Employee By Id
        Task<GeneralResult<EmployeeReadDto>> GetEmployeeByIdAsync(int id);
        /*------------------------------------------------------------------*/
        // Create New Employee
        Task<GeneralResult<EmployeeReadDto>> CreateEmployeeAsync(EmployeeCreateDto employeeCreateDto);
        /*------------------------------------------------------------------*/
        // Delete Employee
        Task<GeneralResult> DeleteEmployeeAsync(int id);
        /*------------------------------------------------------------------*/
    }
}
