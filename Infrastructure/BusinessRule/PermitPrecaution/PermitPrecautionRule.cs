using Entities.Models.PermitPrecaution;
using Entities.Models.RuleCriteria;

namespace BusinessRule.PermitPrecaution
{
    public class PermitPrecautionRule
    {
        public async Task<string> ValidateAllRule(PermitPrecautionModel permitprecaution, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_PermitPrecaution(PermitPrecautionModel permitprecaution)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
