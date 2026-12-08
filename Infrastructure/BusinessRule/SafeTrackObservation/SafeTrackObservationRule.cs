using Entities.Models.SafeTrackObservation;
using Entities.Models.RuleCriteria;

namespace BusinessRule.SafeTrackObservation
{
    public class SafeTrackObservationRule
    {
        public async Task<string> ValidateAllRule(SafeTrackObservationModel safetrackobservation, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_SafeTrackObservation(SafeTrackObservationModel safetrackobservation)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
