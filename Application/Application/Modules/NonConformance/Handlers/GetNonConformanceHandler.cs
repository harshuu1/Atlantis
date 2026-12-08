using MediatR;
using Interfaces;
using Application.Modules.NonConformance.Queries;
using Entities.Models.Response;

namespace Application.Modules.NonConformance.Handlers
{
    public class GetNonConformanceHandler(INonConformance context) : IRequestHandler<GetNonConformanceQuery, Response>
    {
        private readonly INonConformance _context = context;

        public async Task<Response> Handle(GetNonConformanceQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetNonConformance(request.Request);
            return result;
        }
    }
}
