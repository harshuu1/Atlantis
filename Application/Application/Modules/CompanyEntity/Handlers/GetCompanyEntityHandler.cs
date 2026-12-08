using MediatR;
using Interfaces;
using Application.Modules.CompanyEntity.Queries;
using Entities.Models.Response;

namespace Application.Modules.CompanyEntity.Handlers
{
    public class GetCompanyEntityHandler(ICompanyEntity context) : IRequestHandler<GetCompanyEntityQuery, Response>
    {
        private readonly ICompanyEntity _context = context;

        public async Task<Response> Handle(GetCompanyEntityQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetCompanyEntity(request.Request);
            return result;
        }
    }
}
