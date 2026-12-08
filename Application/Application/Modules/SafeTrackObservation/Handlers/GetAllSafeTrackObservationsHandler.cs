using MediatR;
using Interfaces;
using Entities.Models.SafeTrackObservation;
using Application.Modules.SafeTrackObservation.Queries;

namespace Application.Modules.SafeTrackObservation.Handlers
{
    public class GetAllSafeTrackObservationsHandler(ISafeTrackObservation context, IFieldPermission fieldPermission) : IRequestHandler<GetAllSafeTrackObservationsQuery, IEnumerable<SafeTrackObservationModel>>
    {
        private readonly ISafeTrackObservation _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<SafeTrackObservationModel>> Handle(GetAllSafeTrackObservationsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllSafeTrackObservation()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "SafeTrackObservation");
            return items;
        }
    }
}
