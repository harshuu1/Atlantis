using MediatR;
using Interfaces;
using Entities.Models.TrainingSession;
using Application.Modules.TrainingSession.Queries;

namespace Application.Modules.TrainingSession.Handlers
{
    public class GetAllTrainingSessionsHandler(ITrainingSession context, IFieldPermission fieldPermission) : IRequestHandler<GetAllTrainingSessionsQuery, IEnumerable<TrainingSessionModel>>
    {
        private readonly ITrainingSession _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<TrainingSessionModel>> Handle(GetAllTrainingSessionsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllTrainingSession()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "TrainingSession");
            return items;
        }
    }
}
