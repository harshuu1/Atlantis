using Entities.Models.HseLossDetail;
using Entities.Models.RuleCriteria;

namespace BusinessRule.HseLossDetail
{
    public class HseLossDetailRule
    {
        public async Task<string> ValidateAllRule(HseLossDetailModel hselossdetail, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_HseLossDetail(HseLossDetailModel hselossdetail)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
