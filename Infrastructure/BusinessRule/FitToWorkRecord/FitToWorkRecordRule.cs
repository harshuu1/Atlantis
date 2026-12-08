using Entities.Models.FitToWorkRecord;
using Entities.Models.RuleCriteria;

namespace BusinessRule.FitToWorkRecord
{
    public class FitToWorkRecordRule
    {
        public async Task<string> ValidateAllRule(FitToWorkRecordModel fittoworkrecord, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_FitToWorkRecord(FitToWorkRecordModel fittoworkrecord)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
