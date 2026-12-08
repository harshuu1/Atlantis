using MediatR;
using Interfaces;
using Application.Modules.PermitToWork.Queries;
using Entities.Models.Response;

namespace Application.Modules.PermitToWork.Handlers
{
    public class GetPermitToWorkListProfileHandler(IPermitToWork context) : IRequestHandler<GetPermitToWorkListProfileQuery, Response>
    {
        private readonly IPermitToWork _context = context;

        public async Task<Response> Handle(GetPermitToWorkListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPermitToWork_PermitToWorkListProfile(request.Request);
            return result;
        }
    }
}
