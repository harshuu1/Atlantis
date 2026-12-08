using MediatR;
using Interfaces;
using Application.Modules.BusinessUnit.Queries;
using Entities.Models.Response;

namespace Application.Modules.BusinessUnit.Handlers
{
    public class GetBusinessUnitListProfileHandler(IBusinessUnit context) : IRequestHandler<GetBusinessUnitListProfileQuery, Response>
    {
        private readonly IBusinessUnit _context = context;

        public async Task<Response> Handle(GetBusinessUnitListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetBusinessUnit_BusinessUnitListProfile(request.Request);
            return result;
        }
    }
}
