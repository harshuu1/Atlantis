using Entities.Models.OperationalMetricsSheet;
using Entities.Models.RuleCriteria;

namespace BusinessRule.OperationalMetricsSheet
{
    public class OperationalMetricsSheetRule
    {
        public async Task<string> ValidateAllRule(OperationalMetricsSheetModel operationalmetricssheet, string formName)
        {
            var errors = new List<string>();

            if (formName == "OperationalMetricsSheetForm")
            {
                var formValidation = await ValidateForm_OperationalMetricsSheetForm(operationalmetricssheet);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_OperationalMetricsSheet(OperationalMetricsSheetModel operationalmetricssheet)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_OperationalMetricsSheetForm(OperationalMetricsSheetModel operationalmetricssheet)
        {
            var errors = new List<string>();
            var validateOperationalMetricsSheet_Rule = ValidateOperationalMetricsSheet_OperationalMetricsSheetForm(operationalmetricssheet);
            if (!validateOperationalMetricsSheet_Rule.All(v => v.Success))
            {
                errors.AddRange(validateOperationalMetricsSheet_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateOperationalMetricsSheet_OperationalMetricsSheetForm(OperationalMetricsSheetModel operationalmetricssheet)
        {
            var validations = new List<ValidationModel>();
                if ((operationalmetricssheet.Sheetcode != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "SheetCode" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Sheet Reference: Sheet Reference is required.", Success = false, FieldName = "SheetCode" });
                }
                if ((operationalmetricssheet.Manhoursworked > 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "ManHoursWorked" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Man-Hours Worked: Man-Hours Worked must be greater than zero.", Success = false, FieldName = "ManHoursWorked" });
                }
                if ((operationalmetricssheet.Losttimecases >= 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "LostTimeCases" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Lost Time Injuries (LTI): Lost Time Cases cannot be negative.", Success = false, FieldName = "LostTimeCases" });
                }
            return validations;
        }

        }
    }
