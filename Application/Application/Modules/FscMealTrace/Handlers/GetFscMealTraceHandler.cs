using MediatR;
using Interfaces;
using Application.Modules.FscMealTrace.Queries;
using Entities.Models.Response;

namespace Application.Modules.FscMealTrace.Handlers
{
    public class GetFscMealTraceHandler(IFscMealTrace context) : IRequestHandler<GetFscMealTraceQuery, Response>
    {
        private readonly IFscMealTrace _context = context;

        public async Task<Response> Handle(GetFscMealTraceQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFscMealTrace(request.Request);
            return result;
        }
    }
}
