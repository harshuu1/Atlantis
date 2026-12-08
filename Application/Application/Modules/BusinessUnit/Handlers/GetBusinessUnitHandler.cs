using MediatR;
using Interfaces;
using Application.Modules.BusinessUnit.Queries;
using Entities.Models.Response;

namespace Application.Modules.BusinessUnit.Handlers
{
    public class GetBusinessUnitHandler(IBusinessUnit context) : IRequestHandler<GetBusinessUnitQuery, Response>
    {
        private readonly IBusinessUnit _context = context;

        public async Task<Response> Handle(GetBusinessUnitQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetBusinessUnit(request.Request);
            return result;
        }
    }
}
