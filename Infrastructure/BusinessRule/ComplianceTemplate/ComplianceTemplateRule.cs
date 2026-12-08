using Entities.Models.ComplianceTemplate;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ComplianceTemplate
{
    public class ComplianceTemplateRule
    {
        public async Task<string> ValidateAllRule(ComplianceTemplateModel compliancetemplate, string formName)
        {
            var errors = new List<string>();

            if (formName == "ComplianceTemplateForm")
            {
                var formValidation = await ValidateForm_ComplianceTemplateForm(compliancetemplate);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ComplianceTemplate(ComplianceTemplateModel compliancetemplate)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_ComplianceTemplateForm(ComplianceTemplateModel compliancetemplate)
        {
            var errors = new List<string>();
            var validateComplianceTemplate_Rule = ValidateComplianceTemplate_ComplianceTemplateForm(compliancetemplate);
            if (!validateComplianceTemplate_Rule.All(v => v.Success))
            {
                errors.AddRange(validateComplianceTemplate_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateComplianceTemplate_ComplianceTemplateForm(ComplianceTemplateModel compliancetemplate)
        {
            var validations = new List<ValidationModel>();
                if ((compliancetemplate.Templatecode != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "TemplateCode" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Template Code: Template Code is required.", Success = false, FieldName = "TemplateCode" });
                }
                if ((compliancetemplate.Passthresholdpct >= 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "PassThresholdPct" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Pass Threshold (%): Pass Threshold cannot be negative.", Success = false, FieldName = "PassThresholdPct" });
                }
                if ((compliancetemplate.Passthresholdpct <= 100m))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "PassThresholdPct" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Pass Threshold (%): Pass Threshold cannot exceed 100%.", Success = false, FieldName = "PassThresholdPct" });
                }
            return validations;
        }

        }
    }
