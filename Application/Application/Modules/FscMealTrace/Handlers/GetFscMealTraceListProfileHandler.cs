using MediatR;
using Interfaces;
using Application.Modules.FscMealTrace.Queries;
using Entities.Models.Response;

namespace Application.Modules.FscMealTrace.Handlers
{
    public class GetFscMealTraceListProfileHandler(IFscMealTrace context) : IRequestHandler<GetFscMealTraceListProfileQuery, Response>
    {
        private readonly IFscMealTrace _context = context;

        public async Task<Response> Handle(GetFscMealTraceListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFscMealTrace_FscMealTraceListProfile(request.Request);
            return result;
        }
    }
}
