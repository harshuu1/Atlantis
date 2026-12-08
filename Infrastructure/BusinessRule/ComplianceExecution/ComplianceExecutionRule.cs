using Entities.Models.ComplianceExecution;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ComplianceExecution
{
    public class ComplianceExecutionRule
    {
        public async Task<string> ValidateAllRule(ComplianceExecutionModel complianceexecution, string formName)
        {
            var errors = new List<string>();

            if (formName == "ComplianceExecutionForm")
            {
                var formValidation = await ValidateForm_ComplianceExecutionForm(complianceexecution);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ComplianceExecution(ComplianceExecutionModel complianceexecution)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_ComplianceExecutionForm(ComplianceExecutionModel complianceexecution)
        {
            var errors = new List<string>();
            var validateComplianceExecution_Rule = ValidateComplianceExecution_ComplianceExecutionForm(complianceexecution);
            if (!validateComplianceExecution_Rule.All(v => v.Success))
            {
                errors.AddRange(validateComplianceExecution_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateComplianceExecution_ComplianceExecutionForm(ComplianceExecutionModel complianceexecution)
        {
            var validations = new List<ValidationModel>();
                if ((complianceexecution.Executioncode != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "ExecutionCode" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Audit / Inspection No: Execution Number is required.", Success = false, FieldName = "ExecutionCode" });
                }
                if ((complianceexecution.Questionschecked > 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "QuestionsChecked" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Questions Checked: Questions Checked must be greater than zero.", Success = false, FieldName = "QuestionsChecked" });
                }
                if ((complianceexecution.Questionscompliant >= 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "QuestionsCompliant" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Compliant Answers: Compliant count cannot be negative.", Success = false, FieldName = "QuestionsCompliant" });
                }
            return validations;
        }

        }
    }
