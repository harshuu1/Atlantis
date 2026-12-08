using MediatR;
using Interfaces;
using DTOs.PermitTypeMaster;
using Application.Modules.PermitTypeMaster.Queries;
using Entities.Models.PermitTypeMaster;

namespace Application.Modules.PermitTypeMaster.Handlers
{
    public class GetPermitTypeMasterByIdHandler(IPermitTypeMaster context, IFieldPermission fieldPermission) : IRequestHandler<GetPermitTypeMasterByIdQuery, PermitTypeMasterModel?>
    {
        private readonly IPermitTypeMaster _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<PermitTypeMasterModel?> Handle(GetPermitTypeMasterByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetPermitTypeMasterById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "PermitTypeMaster");
            return item;
        }
    }
}
