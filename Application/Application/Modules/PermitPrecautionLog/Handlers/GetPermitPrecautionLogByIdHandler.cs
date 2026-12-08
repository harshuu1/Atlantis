using MediatR;
using Interfaces;
using DTOs.PermitPrecautionLog;
using Application.Modules.PermitPrecautionLog.Queries;
using Entities.Models.PermitPrecautionLog;

namespace Application.Modules.PermitPrecautionLog.Handlers
{
    public class GetPermitPrecautionLogByIdHandler(IPermitPrecautionLog context, IFieldPermission fieldPermission) : IRequestHandler<GetPermitPrecautionLogByIdQuery, PermitPrecautionLogModel?>
    {
        private readonly IPermitPrecautionLog _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<PermitPrecautionLogModel?> Handle(GetPermitPrecautionLogByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetPermitPrecautionLogById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "PermitPrecautionLog");
            return item;
        }
    }
}
