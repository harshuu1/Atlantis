using Entities.Models.ChecklistQuestion;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ChecklistQuestion
{
    public class ChecklistQuestionRule
    {
        public async Task<string> ValidateAllRule(ChecklistQuestionModel checklistquestion, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ChecklistQuestion(ChecklistQuestionModel checklistquestion)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
