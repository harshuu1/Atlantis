using Entities.Models.RiskAssessment;
using Entities.Models.RuleCriteria;

namespace BusinessRule.RiskAssessment
{
    public class RiskAssessmentRule
    {
        public async Task<string> ValidateAllRule(RiskAssessmentModel riskassessment, string formName)
        {
            var errors = new List<string>();

            if (formName == "RiskAssessmentForm")
            {
                var formValidation = await ValidateForm_RiskAssessmentForm(riskassessment);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_RiskAssessment(RiskAssessmentModel riskassessment)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_RiskAssessmentForm(RiskAssessmentModel riskassessment)
        {
            var errors = new List<string>();
            var validateRiskAssessment_Rule = ValidateRiskAssessment_RiskAssessmentForm(riskassessment);
            if (!validateRiskAssessment_Rule.All(v => v.Success))
            {
                errors.AddRange(validateRiskAssessment_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateRiskAssessment_RiskAssessmentForm(RiskAssessmentModel riskassessment)
        {
            var validations = new List<ValidationModel>();
                if ((riskassessment.Assessmentcode != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "AssessmentCode" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Assessment No: Assessment Code is required.", Success = false, FieldName = "AssessmentCode" });
                }
                if ((riskassessment.Initialriskscore >= 1))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "InitialRiskScore" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Initial Risk Score (IRR): Initial Risk Score must be at least 1.", Success = false, FieldName = "InitialRiskScore" });
                }
                if ((riskassessment.Residualriskscore >= 1))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "ResidualRiskScore" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Residual Risk Score (RRR): Residual Risk Score must be at least 1.", Success = false, FieldName = "ResidualRiskScore" });
                }
            return validations;
        }

        }
    }
