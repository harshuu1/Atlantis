using Entities.Models.ContractorFirm;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ContractorFirm
{
    public class ContractorFirmRule
    {
        public async Task<string> ValidateAllRule(ContractorFirmModel contractorfirm, string formName)
        {
            var errors = new List<string>();

            if (formName == "ContractorFirmForm")
            {
                var formValidation = await ValidateForm_ContractorFirmForm(contractorfirm);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ContractorFirm(ContractorFirmModel contractorfirm)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_ContractorFirmForm(ContractorFirmModel contractorfirm)
        {
            var errors = new List<string>();
            var validateContractorFirm_Rule = ValidateContractorFirm_ContractorFirmForm(contractorfirm);
            if (!validateContractorFirm_Rule.All(v => v.Success))
            {
                errors.AddRange(validateContractorFirm_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateContractorFirm_ContractorFirmForm(ContractorFirmModel contractorfirm)
        {
            var validations = new List<ValidationModel>();
                if ((contractorfirm.Contractorcode != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "ContractorCode" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Contractor Code: Contractor Code is required.", Success = false, FieldName = "ContractorCode" });
                }
                if (contractorfirm.Contactemail.Contains("@"))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "ContactEmail" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Contact Email: Contractor Email must be a valid email address.", Success = false, FieldName = "ContactEmail" });
                }
            return validations;
        }

        }
    }
