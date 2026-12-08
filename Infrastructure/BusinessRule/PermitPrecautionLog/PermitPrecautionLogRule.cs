using Entities.Models.PermitPrecautionLog;
using Entities.Models.RuleCriteria;

namespace BusinessRule.PermitPrecautionLog
{
    public class PermitPrecautionLogRule
    {
        public async Task<string> ValidateAllRule(PermitPrecautionLogModel permitprecautionlog, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_PermitPrecautionLog(PermitPrecautionLogModel permitprecautionlog)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
