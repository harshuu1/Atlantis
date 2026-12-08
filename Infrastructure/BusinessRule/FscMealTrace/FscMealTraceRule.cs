using Entities.Models.FscMealTrace;
using Entities.Models.RuleCriteria;

namespace BusinessRule.FscMealTrace
{
    public class FscMealTraceRule
    {
        public async Task<string> ValidateAllRule(FscMealTraceModel fscmealtrace, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_FscMealTrace(FscMealTraceModel fscmealtrace)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
