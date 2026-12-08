using MediatR;
using Interfaces;
using Application.Modules.PermitPrecautionLog.Queries;
using Entities.Models.Response;

namespace Application.Modules.PermitPrecautionLog.Handlers
{
    public class GetPermitPrecautionLogListProfileHandler(IPermitPrecautionLog context) : IRequestHandler<GetPermitPrecautionLogListProfileQuery, Response>
    {
        private readonly IPermitPrecautionLog _context = context;

        public async Task<Response> Handle(GetPermitPrecautionLogListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPermitPrecautionLog_PermitPrecautionLogListProfile(request.Request);
            return result;
        }
    }
}
