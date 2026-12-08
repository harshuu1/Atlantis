using DTOs.TrainingCourse;
using Entities.Models.TrainingCourse;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.TrainingCourse.Queries
{
     public sealed record GetAllTrainingCoursesQuery() : IRequest<IEnumerable<TrainingCourseModel>>;
     public sealed record GetTrainingCourseByIdQuery(Int32 Id) : IRequest<TrainingCourseModel?>;
     public sealed record GetTrainingCourseQuery(Request Request) : IRequest<Response>;
     public sealed record GetTrainingCourseListProfileQuery(Request Request) : IRequest<Response>;
}
