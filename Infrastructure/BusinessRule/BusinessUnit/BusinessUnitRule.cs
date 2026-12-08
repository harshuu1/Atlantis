using Entities.Models.BusinessUnit;
using Entities.Models.RuleCriteria;

namespace BusinessRule.BusinessUnit
{
    public class BusinessUnitRule
    {
        public async Task<string> ValidateAllRule(BusinessUnitModel businessunit, string formName)
        {
            var errors = new List<string>();

            if (formName == "BusinessUnitForm")
            {
                var formValidation = await ValidateForm_BusinessUnitForm(businessunit);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_BusinessUnit(BusinessUnitModel businessunit)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_BusinessUnitForm(BusinessUnitModel businessunit)
        {
            var errors = new List<string>();
            var validateBusinessUnit_Rule = ValidateBusinessUnit_BusinessUnitForm(businessunit);
            if (!validateBusinessUnit_Rule.All(v => v.Success))
            {
                errors.AddRange(validateBusinessUnit_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateBusinessUnit_BusinessUnitForm(BusinessUnitModel businessunit)
        {
            var validations = new List<ValidationModel>();
                if ((businessunit.Bucode != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "BuCode" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Business Unit Code: Business Unit Code is required.", Success = false, FieldName = "BuCode" });
                }
                if ((businessunit.Buname != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "BuName" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Business Unit Name: Business Unit Name is required.", Success = false, FieldName = "BuName" });
                }
            return validations;
        }

        }
    }
