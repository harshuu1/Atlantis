using Entities.Models.TrainingCourse;
using Entities.Models.RuleCriteria;

namespace BusinessRule.TrainingCourse
{
    public class TrainingCourseRule
    {
        public async Task<string> ValidateAllRule(TrainingCourseModel trainingcourse, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_TrainingCourse(TrainingCourseModel trainingcourse)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
