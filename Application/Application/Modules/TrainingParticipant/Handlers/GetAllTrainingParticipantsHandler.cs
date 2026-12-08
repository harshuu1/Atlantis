using MediatR;
using Interfaces;
using Entities.Models.TrainingParticipant;
using Application.Modules.TrainingParticipant.Queries;

namespace Application.Modules.TrainingParticipant.Handlers
{
    public class GetAllTrainingParticipantsHandler(ITrainingParticipant context, IFieldPermission fieldPermission) : IRequestHandler<GetAllTrainingParticipantsQuery, IEnumerable<TrainingParticipantModel>>
    {
        private readonly ITrainingParticipant _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<TrainingParticipantModel>> Handle(GetAllTrainingParticipantsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllTrainingParticipant()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "TrainingParticipant");
            return items;
        }
    }
}
