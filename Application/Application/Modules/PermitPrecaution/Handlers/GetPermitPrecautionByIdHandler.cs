using MediatR;
using Interfaces;
using DTOs.PermitPrecaution;
using Application.Modules.PermitPrecaution.Queries;
using Entities.Models.PermitPrecaution;

namespace Application.Modules.PermitPrecaution.Handlers
{
    public class GetPermitPrecautionByIdHandler(IPermitPrecaution context, IFieldPermission fieldPermission) : IRequestHandler<GetPermitPrecautionByIdQuery, PermitPrecautionModel?>
    {
        private readonly IPermitPrecaution _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<PermitPrecautionModel?> Handle(GetPermitPrecautionByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetPermitPrecautionById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "PermitPrecaution");
            return item;
        }
    }
}
