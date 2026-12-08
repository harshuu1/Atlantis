using MediatR;
using Interfaces;
using Application.Modules.ObservationCategory.Queries;
using Entities.Models.Response;

namespace Application.Modules.ObservationCategory.Handlers
{
    public class GetObservationCategoryHandler(IObservationCategory context) : IRequestHandler<GetObservationCategoryQuery, Response>
    {
        private readonly IObservationCategory _context = context;

        public async Task<Response> Handle(GetObservationCategoryQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetObservationCategory(request.Request);
            return result;
        }
    }
}
