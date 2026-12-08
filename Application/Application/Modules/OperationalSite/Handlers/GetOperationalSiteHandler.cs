using MediatR;
using Interfaces;
using Application.Modules.OperationalSite.Queries;
using Entities.Models.Response;

namespace Application.Modules.OperationalSite.Handlers
{
    public class GetOperationalSiteHandler(IOperationalSite context) : IRequestHandler<GetOperationalSiteQuery, Response>
    {
        private readonly IOperationalSite _context = context;

        public async Task<Response> Handle(GetOperationalSiteQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetOperationalSite(request.Request);
            return result;
        }
    }
}
