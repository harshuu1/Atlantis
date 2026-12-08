using Entities.Models.ChangeManagement;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ChangeManagement
{
    public class ChangeManagementRule
    {
        public async Task<string> ValidateAllRule(ChangeManagementModel changemanagement, string formName)
        {
            var errors = new List<string>();

            if (formName == "ChangeManagementForm")
            {
                var formValidation = await ValidateForm_ChangeManagementForm(changemanagement);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ChangeManagement(ChangeManagementModel changemanagement)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_ChangeManagementForm(ChangeManagementModel changemanagement)
        {
            var errors = new List<string>();
            var validateChangeManagement_Rule = ValidateChangeManagement_ChangeManagementForm(changemanagement);
            if (!validateChangeManagement_Rule.All(v => v.Success))
            {
                errors.AddRange(validateChangeManagement_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateChangeManagement_ChangeManagementForm(ChangeManagementModel changemanagement)
        {
            var validations = new List<ValidationModel>();
                if ((changemanagement.Mocnumber != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "MocNumber" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "MOC Number: MOC Number is required.", Success = false, FieldName = "MocNumber" });
                }
                if ((changemanagement.Changetitle != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "ChangeTitle" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Description of Change: Description of Change is required.", Success = false, FieldName = "ChangeTitle" });
                }
            return validations;
        }

        }
    }
