using MediatR;
using Interfaces;
using DTOs.TrainingCourse;
using Application.Modules.TrainingCourse.Queries;
using Entities.Models.TrainingCourse;

namespace Application.Modules.TrainingCourse.Handlers
{
    public class GetTrainingCourseByIdHandler(ITrainingCourse context, IFieldPermission fieldPermission) : IRequestHandler<GetTrainingCourseByIdQuery, TrainingCourseModel?>
    {
        private readonly ITrainingCourse _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<TrainingCourseModel?> Handle(GetTrainingCourseByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetTrainingCourseById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "TrainingCourse");
            return item;
        }
    }
}
