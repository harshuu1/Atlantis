using MediatR;
using Interfaces;
using Application.Modules.IncidentCategory.Queries;
using Entities.Models.Response;

namespace Application.Modules.IncidentCategory.Handlers
{
    public class GetIncidentCategoryHandler(IIncidentCategory context) : IRequestHandler<GetIncidentCategoryQuery, Response>
    {
        private readonly IIncidentCategory _context = context;

        public async Task<Response> Handle(GetIncidentCategoryQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetIncidentCategory(request.Request);
            return result;
        }
    }
}
