using MediatR;
using Interfaces;
using Application.Modules.CompanyEntity.Queries;
using Entities.Models.Response;

namespace Application.Modules.CompanyEntity.Handlers
{
    public class GetCompanyEntityListProfileHandler(ICompanyEntity context) : IRequestHandler<GetCompanyEntityListProfileQuery, Response>
    {
        private readonly ICompanyEntity _context = context;

        public async Task<Response> Handle(GetCompanyEntityListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetCompanyEntity_CompanyEntityListProfile(request.Request);
            return result;
        }
    }
}
