using MediatR;
using Interfaces;
using Application.Modules.PermitToWork.Queries;
using Entities.Models.Response;

namespace Application.Modules.PermitToWork.Handlers
{
    public class GetPermitToWorkHandler(IPermitToWork context) : IRequestHandler<GetPermitToWorkQuery, Response>
    {
        private readonly IPermitToWork _context = context;

        public async Task<Response> Handle(GetPermitToWorkQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPermitToWork(request.Request);
            return result;
        }
    }
}
