using Entities.Models.HseInvestigation;
using Entities.Models.RuleCriteria;

namespace BusinessRule.HseInvestigation
{
    public class HseInvestigationRule
    {
        public async Task<string> ValidateAllRule(HseInvestigationModel hseinvestigation, string formName)
        {
            var errors = new List<string>();

            if (formName == "HseInvestigationForm")
            {
                var formValidation = await ValidateForm_HseInvestigationForm(hseinvestigation);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_HseInvestigation(HseInvestigationModel hseinvestigation)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_HseInvestigationForm(HseInvestigationModel hseinvestigation)
        {
            var errors = new List<string>();
            var validateHseInvestigation_Rule = ValidateHseInvestigation_HseInvestigationForm(hseinvestigation);
            if (!validateHseInvestigation_Rule.All(v => v.Success))
            {
                errors.AddRange(validateHseInvestigation_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateHseInvestigation_HseInvestigationForm(HseInvestigationModel hseinvestigation)
        {
            var validations = new List<ValidationModel>();
                if ((hseinvestigation.Investigationno != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "InvestigationNo" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Investigation No: Investigation Number is required.", Success = false, FieldName = "InvestigationNo" });
                }
                if ((hseinvestigation.Probabilityrating >= 1))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "ProbabilityRating" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Probability (1-5): Probability Rating must be at least 1.", Success = false, FieldName = "ProbabilityRating" });
                }
                if ((hseinvestigation.Potentialseverity <= 5))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "PotentialSeverity" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Potential Severity (1-5): Potential Severity cannot exceed 5.", Success = false, FieldName = "PotentialSeverity" });
                }
            return validations;
        }

        }
    }
