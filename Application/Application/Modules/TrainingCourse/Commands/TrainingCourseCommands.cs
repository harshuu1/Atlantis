using Entities.Models.TrainingCourse;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.TrainingCourse.CardView;

namespace Application.Modules.TrainingCourse.Commands
{
     public sealed record CreateTrainingCourseCommand(TrainingCourseModel TrainingCourse) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateTrainingCourseCommand(TrainingCourseModel TrainingCourse) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteTrainingCourseCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateTrainingCourseFormCommand(TrainingCourseCardViewProfileDTO trainingcourse) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateTrainingCourseFormCommand(TrainingCourseCardViewProfileDTO trainingcourse) : IRequest<CreationResponseModel<Int32>>;
}
