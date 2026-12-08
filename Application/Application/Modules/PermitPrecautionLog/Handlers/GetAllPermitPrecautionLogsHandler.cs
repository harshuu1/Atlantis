using MediatR;
using Interfaces;
using Entities.Models.PermitPrecautionLog;
using Application.Modules.PermitPrecautionLog.Queries;

namespace Application.Modules.PermitPrecautionLog.Handlers
{
    public class GetAllPermitPrecautionLogsHandler(IPermitPrecautionLog context, IFieldPermission fieldPermission) : IRequestHandler<GetAllPermitPrecautionLogsQuery, IEnumerable<PermitPrecautionLogModel>>
    {
        private readonly IPermitPrecautionLog _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<PermitPrecautionLogModel>> Handle(GetAllPermitPrecautionLogsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllPermitPrecautionLog()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "PermitPrecautionLog");
            return items;
        }
    }
}
