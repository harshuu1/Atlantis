using Entities.Models.CoshhAssessment;
using Entities.Models.RuleCriteria;

namespace BusinessRule.CoshhAssessment
{
    public class CoshhAssessmentRule
    {
        public async Task<string> ValidateAllRule(CoshhAssessmentModel coshhassessment, string formName)
        {
            var errors = new List<string>();

            if (formName == "CoshhAssessmentForm")
            {
                var formValidation = await ValidateForm_CoshhAssessmentForm(coshhassessment);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_CoshhAssessment(CoshhAssessmentModel coshhassessment)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_CoshhAssessmentForm(CoshhAssessmentModel coshhassessment)
        {
            var errors = new List<string>();
            var validateCoshhAssessment_Rule = ValidateCoshhAssessment_CoshhAssessmentForm(coshhassessment);
            if (!validateCoshhAssessment_Rule.All(v => v.Success))
            {
                errors.AddRange(validateCoshhAssessment_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateCoshhAssessment_CoshhAssessmentForm(CoshhAssessmentModel coshhassessment)
        {
            var validations = new List<ValidationModel>();
                if ((coshhassessment.Coshhcode != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "CoshhCode" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "COSHH Code: COSHH Code is required.", Success = false, FieldName = "CoshhCode" });
                }
                if ((coshhassessment.Twa8hrlimit >= 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "Twa8HrLimit" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "8-Hr TWA Limit (ppm): 8-Hr TWA limit cannot be negative.", Success = false, FieldName = "Twa8HrLimit" });
                }
                if ((coshhassessment.Stel15minlimit >= 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "Stel15MinLimit" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "15-Min STEL Limit (ppm): 15-Min STEL limit cannot be negative.", Success = false, FieldName = "Stel15MinLimit" });
                }
            return validations;
        }

        }
    }
