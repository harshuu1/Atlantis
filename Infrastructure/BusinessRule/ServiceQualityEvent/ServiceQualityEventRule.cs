using Entities.Models.ServiceQualityEvent;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ServiceQualityEvent
{
    public class ServiceQualityEventRule
    {
        public async Task<string> ValidateAllRule(ServiceQualityEventModel servicequalityevent, string formName)
        {
            var errors = new List<string>();

            if (formName == "ServiceQualityEventForm")
            {
                var formValidation = await ValidateForm_ServiceQualityEventForm(servicequalityevent);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ServiceQualityEvent(ServiceQualityEventModel servicequalityevent)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_ServiceQualityEventForm(ServiceQualityEventModel servicequalityevent)
        {
            var errors = new List<string>();
            var validateServiceQualityEvent_Rule = ValidateServiceQualityEvent_ServiceQualityEventForm(servicequalityevent);
            if (!validateServiceQualityEvent_Rule.All(v => v.Success))
            {
                errors.AddRange(validateServiceQualityEvent_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateServiceQualityEvent_ServiceQualityEventForm(ServiceQualityEventModel servicequalityevent)
        {
            var validations = new List<ValidationModel>();
                if ((servicequalityevent.Sqnumber != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "SqNumber" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "SQ Event No: SQ Event Number is required.", Success = false, FieldName = "SqNumber" });
                }
                if ((servicequalityevent.Nonproductivehours >= 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "NonProductiveHours" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Non-Productive Hours: Non-Productive Hours cannot be negative.", Success = false, FieldName = "NonProductiveHours" });
                }
                if ((servicequalityevent.Hourlyrate >= 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "HourlyRate" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Hourly Cost Rate: Hourly Rate cannot be negative.", Success = false, FieldName = "HourlyRate" });
                }
            return validations;
        }

        }
    }
