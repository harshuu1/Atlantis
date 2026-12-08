using Entities.Models.PermitToWork;
using Entities.Models.RuleCriteria;

namespace BusinessRule.PermitToWork
{
    public class PermitToWorkRule
    {
        public async Task<string> ValidateAllRule(PermitToWorkModel permittowork, string formName)
        {
            var errors = new List<string>();

            if (formName == "PermitToWorkForm")
            {
                var formValidation = await ValidateForm_PermitToWorkForm(permittowork);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_PermitToWork(PermitToWorkModel permittowork)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_PermitToWorkForm(PermitToWorkModel permittowork)
        {
            var errors = new List<string>();
            var validatePermitToWork_Rule = ValidatePermitToWork_PermitToWorkForm(permittowork);
            if (!validatePermitToWork_Rule.All(v => v.Success))
            {
                errors.AddRange(validatePermitToWork_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidatePermitToWork_PermitToWorkForm(PermitToWorkModel permittowork)
        {
            var validations = new List<ValidationModel>();
                if ((permittowork.Ptwnumber != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "PtwNumber" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "PTW Number: PTW Number is required.", Success = false, FieldName = "PtwNumber" });
                }
                if ((permittowork.Scopesummary != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "ScopeSummary" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Brief Description of Work: Scope of Work description is required.", Success = false, FieldName = "ScopeSummary" });
                }
            return validations;
        }

        }
    }
