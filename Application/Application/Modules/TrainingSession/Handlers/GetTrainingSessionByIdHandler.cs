using MediatR;
using Interfaces;
using DTOs.TrainingSession;
using Application.Modules.TrainingSession.Queries;
using Entities.Models.TrainingSession;

namespace Application.Modules.TrainingSession.Handlers
{
    public class GetTrainingSessionByIdHandler(ITrainingSession context, IFieldPermission fieldPermission) : IRequestHandler<GetTrainingSessionByIdQuery, TrainingSessionModel?>
    {
        private readonly ITrainingSession _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<TrainingSessionModel?> Handle(GetTrainingSessionByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetTrainingSessionById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "TrainingSession");
            return item;
        }
    }
}
