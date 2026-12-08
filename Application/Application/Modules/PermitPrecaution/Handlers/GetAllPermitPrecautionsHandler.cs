using MediatR;
using Interfaces;
using Entities.Models.PermitPrecaution;
using Application.Modules.PermitPrecaution.Queries;

namespace Application.Modules.PermitPrecaution.Handlers
{
    public class GetAllPermitPrecautionsHandler(IPermitPrecaution context, IFieldPermission fieldPermission) : IRequestHandler<GetAllPermitPrecautionsQuery, IEnumerable<PermitPrecautionModel>>
    {
        private readonly IPermitPrecaution _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<PermitPrecautionModel>> Handle(GetAllPermitPrecautionsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllPermitPrecaution()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "PermitPrecaution");
            return items;
        }
    }
}
