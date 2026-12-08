using Entities.Models.HseIncident;
using Entities.Models.RuleCriteria;

namespace BusinessRule.HseIncident
{
    public class HseIncidentRule
    {
        public async Task<string> ValidateAllRule(HseIncidentModel hseincident, string formName)
        {
            var errors = new List<string>();

            if (formName == "HseIncidentForm")
            {
                var formValidation = await ValidateForm_HseIncidentForm(hseincident);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_HseIncident(HseIncidentModel hseincident)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_HseIncidentForm(HseIncidentModel hseincident)
        {
            var errors = new List<string>();
            var validateHseIncident_Rule = ValidateHseIncident_HseIncidentForm(hseincident);
            if (!validateHseIncident_Rule.All(v => v.Success))
            {
                errors.AddRange(validateHseIncident_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateHseIncident_HseIncidentForm(HseIncidentModel hseincident)
        {
            var validations = new List<ValidationModel>();
                if ((hseincident.Eventnumber != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "EventNumber" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Event Number: Event Number is required.", Success = false, FieldName = "EventNumber" });
                }
                if ((hseincident.Severitylevel >= 1))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "SeverityLevel" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Severity (1-5): Severity Level must be between 1 and 5.", Success = false, FieldName = "SeverityLevel" });
                }
                if ((hseincident.Severitylevel <= 5))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "SeverityLevel" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Severity (1-5): Severity Level cannot exceed 5.", Success = false, FieldName = "SeverityLevel" });
                }
                if ((hseincident.Likelihoodlevel >= 1))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "LikelihoodLevel" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Likelihood (1-5): Likelihood Level must be between 1 and 5.", Success = false, FieldName = "LikelihoodLevel" });
                }
                if ((hseincident.Likelihoodlevel <= 5))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "LikelihoodLevel" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Likelihood (1-5): Likelihood Level cannot exceed 5.", Success = false, FieldName = "LikelihoodLevel" });
                }
            return validations;
        }

        }
    }
