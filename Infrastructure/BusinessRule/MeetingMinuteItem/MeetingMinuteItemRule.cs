using Entities.Models.MeetingMinuteItem;
using Entities.Models.RuleCriteria;

namespace BusinessRule.MeetingMinuteItem
{
    public class MeetingMinuteItemRule
    {
        public async Task<string> ValidateAllRule(MeetingMinuteItemModel meetingminuteitem, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_MeetingMinuteItem(MeetingMinuteItemModel meetingminuteitem)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
