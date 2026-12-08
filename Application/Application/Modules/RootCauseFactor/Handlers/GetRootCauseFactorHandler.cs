using MediatR;
using Interfaces;
using Application.Modules.RootCauseFactor.Queries;
using Entities.Models.Response;

namespace Application.Modules.RootCauseFactor.Handlers
{
    public class GetRootCauseFactorHandler(IRootCauseFactor context) : IRequestHandler<GetRootCauseFactorQuery, Response>
    {
        private readonly IRootCauseFactor _context = context;

        public async Task<Response> Handle(GetRootCauseFactorQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetRootCauseFactor(request.Request);
            return result;
        }
    }
}
