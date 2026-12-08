using Entities.Models.ActionPriority;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ActionPriority
{
    public class ActionPriorityRule
    {
        public async Task<string> ValidateAllRule(ActionPriorityModel actionpriority, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ActionPriority(ActionPriorityModel actionpriority)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
