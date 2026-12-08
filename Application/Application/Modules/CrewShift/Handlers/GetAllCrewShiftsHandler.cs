using MediatR;
using Interfaces;
using Entities.Models.CrewShift;
using Application.Modules.CrewShift.Queries;

namespace Application.Modules.CrewShift.Handlers
{
    public class GetAllCrewShiftsHandler(ICrewShift context, IFieldPermission fieldPermission) : IRequestHandler<GetAllCrewShiftsQuery, IEnumerable<CrewShiftModel>>
    {
        private readonly ICrewShift _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<CrewShiftModel>> Handle(GetAllCrewShiftsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllCrewShift()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "CrewShift");
            return items;
        }
    }
}
