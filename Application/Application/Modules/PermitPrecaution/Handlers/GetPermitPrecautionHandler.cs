using MediatR;
using Interfaces;
using Application.Modules.PermitPrecaution.Queries;
using Entities.Models.Response;

namespace Application.Modules.PermitPrecaution.Handlers
{
    public class GetPermitPrecautionHandler(IPermitPrecaution context) : IRequestHandler<GetPermitPrecautionQuery, Response>
    {
        private readonly IPermitPrecaution _context = context;

        public async Task<Response> Handle(GetPermitPrecautionQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPermitPrecaution(request.Request);
            return result;
        }
    }
}
