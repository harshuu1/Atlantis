using MediatR;
using Interfaces;
using Application.Modules.RootCauseFactor.Queries;
using Entities.Models.Response;

namespace Application.Modules.RootCauseFactor.Handlers
{
    public class GetRootCauseFactorListProfileHandler(IRootCauseFactor context) : IRequestHandler<GetRootCauseFactorListProfileQuery, Response>
    {
        private readonly IRootCauseFactor _context = context;

        public async Task<Response> Handle(GetRootCauseFactorListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetRootCauseFactor_RootCauseFactorListProfile(request.Request);
            return result;
        }
    }
}
