using MediatR;
using Interfaces;
using DTOs.CrewShift;
using Application.Modules.CrewShift.Queries;
using Entities.Models.CrewShift;

namespace Application.Modules.CrewShift.Handlers
{
    public class GetCrewShiftByIdHandler(ICrewShift context, IFieldPermission fieldPermission) : IRequestHandler<GetCrewShiftByIdQuery, CrewShiftModel?>
    {
        private readonly ICrewShift _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<CrewShiftModel?> Handle(GetCrewShiftByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetCrewShiftById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "CrewShift");
            return item;
        }
    }
}
