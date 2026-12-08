using Entities.Models.EquipmentRegistry;
using Entities.Models.RuleCriteria;

namespace BusinessRule.EquipmentRegistry
{
    public class EquipmentRegistryRule
    {
        public async Task<string> ValidateAllRule(EquipmentRegistryModel equipmentregistry, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_EquipmentRegistry(EquipmentRegistryModel equipmentregistry)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
