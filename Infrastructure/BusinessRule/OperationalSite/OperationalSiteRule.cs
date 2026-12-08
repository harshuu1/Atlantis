using Entities.Models.OperationalSite;
using Entities.Models.RuleCriteria;

namespace BusinessRule.OperationalSite
{
    public class OperationalSiteRule
    {
        public async Task<string> ValidateAllRule(OperationalSiteModel operationalsite, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_OperationalSite(OperationalSiteModel operationalsite)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
