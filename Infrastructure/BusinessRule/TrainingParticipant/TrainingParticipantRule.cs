using Entities.Models.TrainingParticipant;
using Entities.Models.RuleCriteria;

namespace BusinessRule.TrainingParticipant
{
    public class TrainingParticipantRule
    {
        public async Task<string> ValidateAllRule(TrainingParticipantModel trainingparticipant, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_TrainingParticipant(TrainingParticipantModel trainingparticipant)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
