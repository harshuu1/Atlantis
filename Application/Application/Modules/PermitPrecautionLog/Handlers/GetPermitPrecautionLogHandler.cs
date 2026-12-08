using MediatR;
using Interfaces;
using Application.Modules.PermitPrecautionLog.Queries;
using Entities.Models.Response;

namespace Application.Modules.PermitPrecautionLog.Handlers
{
    public class GetPermitPrecautionLogHandler(IPermitPrecautionLog context) : IRequestHandler<GetPermitPrecautionLogQuery, Response>
    {
        private readonly IPermitPrecautionLog _context = context;

        public async Task<Response> Handle(GetPermitPrecautionLogQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPermitPrecautionLog(request.Request);
            return result;
        }
    }
}
