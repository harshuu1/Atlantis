using MediatR;
using Interfaces;
using Application.Modules.IncidentCategory.Queries;
using Entities.Models.Response;

namespace Application.Modules.IncidentCategory.Handlers
{
    public class GetIncidentCategoryListProfileHandler(IIncidentCategory context) : IRequestHandler<GetIncidentCategoryListProfileQuery, Response>
    {
        private readonly IIncidentCategory _context = context;

        public async Task<Response> Handle(GetIncidentCategoryListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetIncidentCategory_IncidentCategoryListProfile(request.Request);
            return result;
        }
    }
}
