using MediatR;
using Interfaces;
using Entities.Models.WorkLocation;
using Application.Modules.WorkLocation.Queries;

namespace Application.Modules.WorkLocation.Handlers
{
    public class GetAllWorkLocationsHandler(IWorkLocation context, IFieldPermission fieldPermission) : IRequestHandler<GetAllWorkLocationsQuery, IEnumerable<WorkLocationModel>>
    {
        private readonly IWorkLocation _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<WorkLocationModel>> Handle(GetAllWorkLocationsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllWorkLocation()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "WorkLocation");
            return items;
        }
    }
}
