using Entities.Models.ControlledLibraryDoc;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ControlledLibraryDoc
{
    public class ControlledLibraryDocRule
    {
        public async Task<string> ValidateAllRule(ControlledLibraryDocModel controlledlibrarydoc, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ControlledLibraryDoc(ControlledLibraryDocModel controlledlibrarydoc)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
