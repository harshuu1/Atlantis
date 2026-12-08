using MediatR;
using Interfaces;
using Application.Modules.NonConformance.Queries;
using Entities.Models.Response;

namespace Application.Modules.NonConformance.Handlers
{
    public class GetNonConformanceListProfileHandler(INonConformance context) : IRequestHandler<GetNonConformanceListProfileQuery, Response>
    {
        private readonly INonConformance _context = context;

        public async Task<Response> Handle(GetNonConformanceListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetNonConformance_NonConformanceListProfile(request.Request);
            return result;
        }
    }
}
