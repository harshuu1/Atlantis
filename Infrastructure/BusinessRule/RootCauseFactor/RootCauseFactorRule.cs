using Entities.Models.RootCauseFactor;
using Entities.Models.RuleCriteria;

namespace BusinessRule.RootCauseFactor
{
    public class RootCauseFactorRule
    {
        public async Task<string> ValidateAllRule(RootCauseFactorModel rootcausefactor, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_RootCauseFactor(RootCauseFactorModel rootcausefactor)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
