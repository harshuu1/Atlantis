using MediatR;
using Interfaces;
using Application.Modules.PermitTypeMaster.Queries;
using Entities.Models.Response;

namespace Application.Modules.PermitTypeMaster.Handlers
{
    public class GetPermitTypeMasterListProfileHandler(IPermitTypeMaster context) : IRequestHandler<GetPermitTypeMasterListProfileQuery, Response>
    {
        private readonly IPermitTypeMaster _context = context;

        public async Task<Response> Handle(GetPermitTypeMasterListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPermitTypeMaster_PermitTypeMasterListProfile(request.Request);
            return result;
        }
    }
}
