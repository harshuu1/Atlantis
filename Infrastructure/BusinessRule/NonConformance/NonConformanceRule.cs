using Entities.Models.NonConformance;
using Entities.Models.RuleCriteria;

namespace BusinessRule.NonConformance
{
    public class NonConformanceRule
    {
        public async Task<string> ValidateAllRule(NonConformanceModel nonconformance, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_NonConformance(NonConformanceModel nonconformance)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
