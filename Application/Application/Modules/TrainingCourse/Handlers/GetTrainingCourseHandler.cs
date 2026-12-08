using MediatR;
using Interfaces;
using Application.Modules.TrainingCourse.Queries;
using Entities.Models.Response;

namespace Application.Modules.TrainingCourse.Handlers
{
    public class GetTrainingCourseHandler(ITrainingCourse context) : IRequestHandler<GetTrainingCourseQuery, Response>
    {
        private readonly ITrainingCourse _context = context;

        public async Task<Response> Handle(GetTrainingCourseQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetTrainingCourse(request.Request);
            return result;
        }
    }
}
