using Entities.Models.SafetyMeeting;
using Entities.Models.RuleCriteria;

namespace BusinessRule.SafetyMeeting
{
    public class SafetyMeetingRule
    {
        public async Task<string> ValidateAllRule(SafetyMeetingModel safetymeeting, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_SafetyMeeting(SafetyMeetingModel safetymeeting)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
