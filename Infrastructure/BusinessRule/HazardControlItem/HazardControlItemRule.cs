using Entities.Models.HazardControlItem;
using Entities.Models.RuleCriteria;

namespace BusinessRule.HazardControlItem
{
    public class HazardControlItemRule
    {
        public async Task<string> ValidateAllRule(HazardControlItemModel hazardcontrolitem, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_HazardControlItem(HazardControlItemModel hazardcontrolitem)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
