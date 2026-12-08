using MediatR;
using Interfaces;
using Application.Modules.TrainingCourse.Queries;
using Entities.Models.Response;

namespace Application.Modules.TrainingCourse.Handlers
{
    public class GetTrainingCourseListProfileHandler(ITrainingCourse context) : IRequestHandler<GetTrainingCourseListProfileQuery, Response>
    {
        private readonly ITrainingCourse _context = context;

        public async Task<Response> Handle(GetTrainingCourseListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetTrainingCourse_TrainingCourseListProfile(request.Request);
            return result;
        }
    }
}
