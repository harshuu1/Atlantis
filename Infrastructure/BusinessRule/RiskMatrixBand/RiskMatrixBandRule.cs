using Entities.Models.RiskMatrixBand;
using Entities.Models.RuleCriteria;

namespace BusinessRule.RiskMatrixBand
{
    public class RiskMatrixBandRule
    {
        public async Task<string> ValidateAllRule(RiskMatrixBandModel riskmatrixband, string formName)
        {
            var errors = new List<string>();

            if (formName == "RiskMatrixBandForm")
            {
                var formValidation = await ValidateForm_RiskMatrixBandForm(riskmatrixband);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_RiskMatrixBand(RiskMatrixBandModel riskmatrixband)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_RiskMatrixBandForm(RiskMatrixBandModel riskmatrixband)
        {
            var errors = new List<string>();
            var validateRiskMatrixBand_Rule = ValidateRiskMatrixBand_RiskMatrixBandForm(riskmatrixband);
            if (!validateRiskMatrixBand_Rule.All(v => v.Success))
            {
                errors.AddRange(validateRiskMatrixBand_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateRiskMatrixBand_RiskMatrixBandForm(RiskMatrixBandModel riskmatrixband)
        {
            var validations = new List<ValidationModel>();
                if ((riskmatrixband.Severityvalue >= 1))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "SeverityValue" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Severity (1-5): Severity must be at least 1.", Success = false, FieldName = "SeverityValue" });
                }
                if ((riskmatrixband.Severityvalue <= 5))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "SeverityValue" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Severity (1-5): Severity cannot exceed 5.", Success = false, FieldName = "SeverityValue" });
                }
                if ((riskmatrixband.Likelihoodvalue >= 1))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "LikelihoodValue" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Likelihood (1-5): Likelihood must be at least 1.", Success = false, FieldName = "LikelihoodValue" });
                }
                if ((riskmatrixband.Likelihoodvalue <= 5))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "LikelihoodValue" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Likelihood (1-5): Likelihood cannot exceed 5.", Success = false, FieldName = "LikelihoodValue" });
                }
            return validations;
        }

        }
    }
