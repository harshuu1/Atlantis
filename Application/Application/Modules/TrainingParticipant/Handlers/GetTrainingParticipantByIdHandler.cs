using MediatR;
using Interfaces;
using DTOs.TrainingParticipant;
using Application.Modules.TrainingParticipant.Queries;
using Entities.Models.TrainingParticipant;

namespace Application.Modules.TrainingParticipant.Handlers
{
    public class GetTrainingParticipantByIdHandler(ITrainingParticipant context, IFieldPermission fieldPermission) : IRequestHandler<GetTrainingParticipantByIdQuery, TrainingParticipantModel?>
    {
        private readonly ITrainingParticipant _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<TrainingParticipantModel?> Handle(GetTrainingParticipantByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetTrainingParticipantById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "TrainingParticipant");
            return item;
        }
    }
}
