using Entities.Models.MeetingCategory;
using Entities.Models.RuleCriteria;

namespace BusinessRule.MeetingCategory
{
    public class MeetingCategoryRule
    {
        public async Task<string> ValidateAllRule(MeetingCategoryModel meetingcategory, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_MeetingCategory(MeetingCategoryModel meetingcategory)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
