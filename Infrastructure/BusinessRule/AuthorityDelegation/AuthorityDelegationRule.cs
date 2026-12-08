using Entities.Models.AuthorityDelegation;
using Entities.Models.RuleCriteria;

namespace BusinessRule.AuthorityDelegation
{
    public class AuthorityDelegationRule
    {
        public async Task<string> ValidateAllRule(AuthorityDelegationModel authoritydelegation, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_AuthorityDelegation(AuthorityDelegationModel authoritydelegation)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
