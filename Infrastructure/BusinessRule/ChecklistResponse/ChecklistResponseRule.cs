using Entities.Models.ChecklistResponse;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ChecklistResponse
{
    public class ChecklistResponseRule
    {
        public async Task<string> ValidateAllRule(ChecklistResponseModel checklistresponse, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ChecklistResponse(ChecklistResponseModel checklistresponse)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
