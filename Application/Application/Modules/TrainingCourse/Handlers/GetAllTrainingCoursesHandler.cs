using MediatR;
using Interfaces;
using Entities.Models.TrainingCourse;
using Application.Modules.TrainingCourse.Queries;

namespace Application.Modules.TrainingCourse.Handlers
{
    public class GetAllTrainingCoursesHandler(ITrainingCourse context, IFieldPermission fieldPermission) : IRequestHandler<GetAllTrainingCoursesQuery, IEnumerable<TrainingCourseModel>>
    {
        private readonly ITrainingCourse _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<TrainingCourseModel>> Handle(GetAllTrainingCoursesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllTrainingCourse()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "TrainingCourse");
            return items;
        }
    }
}
