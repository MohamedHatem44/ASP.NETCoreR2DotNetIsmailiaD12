using CompanySystem.Common;
using CompanySystem.DAL;
using FluentValidation;
using System.Collections;
using System.Threading.Tasks;

namespace CompanySystem.BLL
{
    public class EmployeeManager : IEmployeeManager
    {
        /*------------------------------------------------------------------*/
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<EmployeeCreateDto> _validator;
        /*------------------------------------------------------------------*/
        public EmployeeManager(IUnitOfWork unitOfWork, IValidator<EmployeeCreateDto> validator)
        {
            _unitOfWork = unitOfWork;
            _validator = validator;
        }
        /*------------------------------------------------------------------*/
        public async Task<GeneralResult<IEnumerable<EmployeeReadDto>>> GetAllEmployeesAsync()
        {
            var employees = await _unitOfWork.EmployeeRepository.GetAllWithDepartmentAsync();
            var employeesReadDto = employees.Select(e => new EmployeeReadDto
            {
                Id = e.Id,
                Name = e.Name,
                Age = e.Age,
                Salary = e.Salary,
                DepartmentId = e.DepartmentId,
                Department = e.Department.Name
            }).ToList();

            return GeneralResult<IEnumerable<EmployeeReadDto>>.SuccessResult(employeesReadDto);
        }
        /*------------------------------------------------------------------*/
        public async Task<GeneralResult<EmployeeReadDto>> GetEmployeeByIdAsync(int id)
        {
            var employee = await _unitOfWork.EmployeeRepository.GetByIdWithDepartmentAsync(id);
            if (employee == null)
            {
                //return null;
                // To Do Handle Response Not Found
                return GeneralResult<EmployeeReadDto>.NotFound();
            }

            var employeeReadDto = new EmployeeReadDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Age = employee.Age,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId,
                Department = employee.Department.Name
            };
            return GeneralResult<EmployeeReadDto>.SuccessResult(employeeReadDto);
        }
        /*------------------------------------------------------------------*/
        public async Task<GeneralResult<EmployeeReadDto>> CreateEmployeeAsync(EmployeeCreateDto employeeCreateDto)
        {
            // Validation
            var validationResult = await _validator.ValidateAsync(employeeCreateDto);
            if (!validationResult.IsValid)
            {
                // Handle Validations
                // To Do Handle Response
                // Mapping
                Dictionary<string, List<Errors>> errors = validationResult.Errors
                    .GroupBy(r => r.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => new Errors
                        {
                            Code = e.ErrorCode,
                            Description = e.ErrorMessage
                        }).ToList()
                    );

                return GeneralResult<EmployeeReadDto>.Fail(errors);

            }

            var deprtment = await _unitOfWork.DepartmentRepository.GetByIdAsync(employeeCreateDto.DepartmentId);
            if(deprtment == null)
            {
                return GeneralResult<EmployeeReadDto>.NotFound("Department Not Found");
            }

            var employee = new Employee
            {
                Name = employeeCreateDto.Name,
                Age = employeeCreateDto.Age,
                Salary = employeeCreateDto.Salary,
                DepartmentId = employeeCreateDto.DepartmentId
            };

            _unitOfWork.EmployeeRepository.Insert(employee);
            await _unitOfWork.SaveChangesAsync();

            var employeeReadDto = new EmployeeReadDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Age = employee.Age,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId,
            };

            return GeneralResult<EmployeeReadDto>.SuccessResult(employeeReadDto);
        }
        /*------------------------------------------------------------------*/
        public async Task<GeneralResult> DeleteEmployeeAsync(int id)
        {
            var employee = await _unitOfWork.EmployeeRepository.GetByIdAsync(id);
            if (employee == null)
            {
                return GeneralResult.NotFound();
            }
            _unitOfWork.EmployeeRepository.Delete(employee);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.SuccessResult();
        }
        /*------------------------------------------------------------------*/
    }
}
