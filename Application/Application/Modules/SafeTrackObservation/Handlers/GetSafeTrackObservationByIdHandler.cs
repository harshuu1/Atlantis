using MediatR;
using Interfaces;
using DTOs.SafeTrackObservation;
using Application.Modules.SafeTrackObservation.Queries;
using Entities.Models.SafeTrackObservation;

namespace Application.Modules.SafeTrackObservation.Handlers
{
    public class GetSafeTrackObservationByIdHandler(ISafeTrackObservation context, IFieldPermission fieldPermission) : IRequestHandler<GetSafeTrackObservationByIdQuery, SafeTrackObservationModel?>
    {
        private readonly ISafeTrackObservation _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<SafeTrackObservationModel?> Handle(GetSafeTrackObservationByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetSafeTrackObservationById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "SafeTrackObservation");
            return item;
        }
    }
}
