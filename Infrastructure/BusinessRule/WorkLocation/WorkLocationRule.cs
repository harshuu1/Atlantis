using Entities.Models.WorkLocation;
using Entities.Models.RuleCriteria;

namespace BusinessRule.WorkLocation
{
    public class WorkLocationRule
    {
        public async Task<string> ValidateAllRule(WorkLocationModel worklocation, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_WorkLocation(WorkLocationModel worklocation)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
