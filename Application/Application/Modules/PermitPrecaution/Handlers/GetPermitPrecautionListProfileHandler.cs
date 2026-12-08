using MediatR;
using Interfaces;
using Application.Modules.PermitPrecaution.Queries;
using Entities.Models.Response;

namespace Application.Modules.PermitPrecaution.Handlers
{
    public class GetPermitPrecautionListProfileHandler(IPermitPrecaution context) : IRequestHandler<GetPermitPrecautionListProfileQuery, Response>
    {
        private readonly IPermitPrecaution _context = context;

        public async Task<Response> Handle(GetPermitPrecautionListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPermitPrecaution_PermitPrecautionListProfile(request.Request);
            return result;
        }
    }
}
