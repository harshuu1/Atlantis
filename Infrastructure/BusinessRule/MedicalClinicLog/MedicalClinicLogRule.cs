using Entities.Models.MedicalClinicLog;
using Entities.Models.RuleCriteria;

namespace BusinessRule.MedicalClinicLog
{
    public class MedicalClinicLogRule
    {
        public async Task<string> ValidateAllRule(MedicalClinicLogModel medicalcliniclog, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_MedicalClinicLog(MedicalClinicLogModel medicalcliniclog)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
