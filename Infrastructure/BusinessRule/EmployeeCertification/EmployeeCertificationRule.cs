using Entities.Models.EmployeeCertification;
using Entities.Models.RuleCriteria;

namespace BusinessRule.EmployeeCertification
{
    public class EmployeeCertificationRule
    {
        public async Task<string> ValidateAllRule(EmployeeCertificationModel employeecertification, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_EmployeeCertification(EmployeeCertificationModel employeecertification)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
