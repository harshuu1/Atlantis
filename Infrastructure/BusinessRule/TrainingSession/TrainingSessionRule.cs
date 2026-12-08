using Entities.Models.TrainingSession;
using Entities.Models.RuleCriteria;

namespace BusinessRule.TrainingSession
{
    public class TrainingSessionRule
    {
        public async Task<string> ValidateAllRule(TrainingSessionModel trainingsession, string formName)
        {
            var errors = new List<string>();

            if (formName == "TrainingSessionForm")
            {
                var formValidation = await ValidateForm_TrainingSessionForm(trainingsession);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_TrainingSession(TrainingSessionModel trainingsession)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_TrainingSessionForm(TrainingSessionModel trainingsession)
        {
            var errors = new List<string>();
            var validateTrainingSession_Rule = ValidateTrainingSession_TrainingSessionForm(trainingsession);
            if (!validateTrainingSession_Rule.All(v => v.Success))
            {
                errors.AddRange(validateTrainingSession_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateTrainingSession_TrainingSessionForm(TrainingSessionModel trainingsession)
        {
            var validations = new List<ValidationModel>();
                if ((trainingsession.Sessioncode != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "SessionCode" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Session Code: Session Code is required.", Success = false, FieldName = "SessionCode" });
                }
                if ((trainingsession.Enrolledcount > 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "EnrolledCount" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Enrolled Trainees: Enrolled Trainees must be greater than zero.", Success = false, FieldName = "EnrolledCount" });
                }
                if ((trainingsession.Costperparticipant >= 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "CostPerParticipant" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Cost Per Trainee: Cost Per Participant cannot be negative.", Success = false, FieldName = "CostPerParticipant" });
                }
            return validations;
        }

        }
    }
