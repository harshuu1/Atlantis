using Entities.Models.CompanyEntity;
using Entities.Models.RuleCriteria;

namespace BusinessRule.CompanyEntity
{
    public class CompanyEntityRule
    {
        public async Task<string> ValidateAllRule(CompanyEntityModel companyentity, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_CompanyEntity(CompanyEntityModel companyentity)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
