using Entities.Models.HseSafetyAlert;
using Entities.Models.RuleCriteria;

namespace BusinessRule.HseSafetyAlert
{
    public class HseSafetyAlertRule
    {
        public async Task<string> ValidateAllRule(HseSafetyAlertModel hsesafetyalert, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_HseSafetyAlert(HseSafetyAlertModel hsesafetyalert)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
