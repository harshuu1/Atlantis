using Entities.Models.PortalDiscussion;
using Entities.Models.RuleCriteria;

namespace BusinessRule.PortalDiscussion
{
    public class PortalDiscussionRule
    {
        public async Task<string> ValidateAllRule(PortalDiscussionModel portaldiscussion, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_PortalDiscussion(PortalDiscussionModel portaldiscussion)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
