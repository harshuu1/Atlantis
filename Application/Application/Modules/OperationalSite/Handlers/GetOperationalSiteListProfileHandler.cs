using MediatR;
using Interfaces;
using Application.Modules.OperationalSite.Queries;
using Entities.Models.Response;

namespace Application.Modules.OperationalSite.Handlers
{
    public class GetOperationalSiteListProfileHandler(IOperationalSite context) : IRequestHandler<GetOperationalSiteListProfileQuery, Response>
    {
        private readonly IOperationalSite _context = context;

        public async Task<Response> Handle(GetOperationalSiteListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetOperationalSite_OperationalSiteListProfile(request.Request);
            return result;
        }
    }
}
