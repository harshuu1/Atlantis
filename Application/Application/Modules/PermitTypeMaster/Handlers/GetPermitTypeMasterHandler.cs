using MediatR;
using Interfaces;
using Application.Modules.PermitTypeMaster.Queries;
using Entities.Models.Response;

namespace Application.Modules.PermitTypeMaster.Handlers
{
    public class GetPermitTypeMasterHandler(IPermitTypeMaster context) : IRequestHandler<GetPermitTypeMasterQuery, Response>
    {
        private readonly IPermitTypeMaster _context = context;

        public async Task<Response> Handle(GetPermitTypeMasterQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPermitTypeMaster(request.Request);
            return result;
        }
    }
}
