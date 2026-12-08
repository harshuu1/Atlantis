using MediatR;
using Interfaces;
using DTOs.WorkLocation;
using Application.Modules.WorkLocation.Queries;
using Entities.Models.WorkLocation;

namespace Application.Modules.WorkLocation.Handlers
{
    public class GetWorkLocationByIdHandler(IWorkLocation context, IFieldPermission fieldPermission) : IRequestHandler<GetWorkLocationByIdQuery, WorkLocationModel?>
    {
        private readonly IWorkLocation _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<WorkLocationModel?> Handle(GetWorkLocationByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetWorkLocationById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "WorkLocation");
            return item;
        }
    }
}
