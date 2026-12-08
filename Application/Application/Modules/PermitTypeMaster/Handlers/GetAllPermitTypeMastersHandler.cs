using MediatR;
using Interfaces;
using Entities.Models.PermitTypeMaster;
using Application.Modules.PermitTypeMaster.Queries;

namespace Application.Modules.PermitTypeMaster.Handlers
{
    public class GetAllPermitTypeMastersHandler(IPermitTypeMaster context, IFieldPermission fieldPermission) : IRequestHandler<GetAllPermitTypeMastersQuery, IEnumerable<PermitTypeMasterModel>>
    {
        private readonly IPermitTypeMaster _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<PermitTypeMasterModel>> Handle(GetAllPermitTypeMastersQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllPermitTypeMaster()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "PermitTypeMaster");
            return items;
        }
    }
}
