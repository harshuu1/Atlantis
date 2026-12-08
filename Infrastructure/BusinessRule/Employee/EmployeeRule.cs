using Entities.Models.Employee;
using Entities.Models.RuleCriteria;

namespace BusinessRule.Employee
{
    public class EmployeeRule
    {
        public async Task<string> ValidateAllRule(EmployeeModel employee, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_Employee(EmployeeModel employee)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
