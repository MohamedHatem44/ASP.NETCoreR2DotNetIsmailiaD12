using CompanySystem.DAL;
using FluentValidation;

namespace CompanySystem.BLL
{
    public class EmployeeCreateDtoValidator : AbstractValidator<EmployeeCreateDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeCreateDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(e => e.Name)
                //.Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Name is required.")
                .WithErrorCode("ERR-01")
                .MinimumLength(3)
                .WithMessage("Name must be at least 3 characters long.")
                .WithErrorCode("ERR-02")
                .MaximumLength(100)
                .WithMessage("Name must not exceed 100 characters.")
                .WithErrorCode("ERR-03")
                .MustAsync(CheckNameIsUnique);

            RuleFor(e => e.Age)
                .InclusiveBetween(18, 65)
                .WithMessage("Age must be between 18 and 65.")
                .WithErrorCode("ERR-04");

            RuleFor(e => e.Salary)
                .InclusiveBetween(1000, 5000)
                .WithMessage("Salary must be between 1000 and 5000.")
                .WithErrorCode("ERR-05");

            RuleFor(e => e.DepartmentId)
                .GreaterThan(0)
                .WithMessage("Department ID must be greater than 0.")
                .WithErrorCode("ERR-06");

            //RuleFor(e => e.Name)
            //    .MinimumLength(3)
            //    .WithMessage("Name must be at least 3 characters long.")
            //    .WithErrorCode("ERR-02")
            //    .MaximumLength(100)
            //    .WithMessage("Name must not exceed 100 characters.")
            //    .WithErrorCode("ERR-03")
            //    .When(e => !string.IsNullOrWhiteSpace(e.Name));
        }

        private async Task<bool> CheckNameIsUnique(string name, CancellationToken cancellationToken)
        {
            var employees = await _unitOfWork.EmployeeRepository.GetAllAsync();
            var isUnique = employees.Any(e => e.Name == name);
            return !isUnique;
        }
    }
}
