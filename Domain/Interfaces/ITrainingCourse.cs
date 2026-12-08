using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.TrainingCourse;
using DTOs.TrainingCourse;

namespace Interfaces
    {
    public interface ITrainingCourse
    {
        Task<Response>GetTrainingCourse(Request request);
        Task<List<TrainingCourseModel>> GetAllTrainingCourse();
        Task<TrainingCourseModel?> GetTrainingCourseById(Int32 id);
        Task<Response> GetTrainingCourse_TrainingCourseListProfile(Request request);
        Task<IEnumerable<TrainingCourseReferenceResponse>> GetTrainingCourseReferencesAsync(Int32 trainingcourseId);
        Task<CreationResponseModel<Int32>>CreateTrainingCourse(TrainingCourseModel trainingcourse);
        Task<CreationResponseModel<Int32>>UpdateTrainingCourse(TrainingCourseModel trainingcourse);
        Task<bool>DeleteTrainingCourse(Int32 id);
        Task<CreationResponseModel<Int32>>CreateTrainingCourseForm(TrainingCourseModel trainingcourse);
        Task<CreationResponseModel<Int32>>UpdateTrainingCourseForm(TrainingCourseModel trainingcourse);
    }
}
