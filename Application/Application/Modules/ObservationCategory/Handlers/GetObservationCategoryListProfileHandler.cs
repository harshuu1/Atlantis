using MediatR;
using Interfaces;
using Application.Modules.ObservationCategory.Queries;
using Entities.Models.Response;

namespace Application.Modules.ObservationCategory.Handlers
{
    public class GetObservationCategoryListProfileHandler(IObservationCategory context) : IRequestHandler<GetObservationCategoryListProfileQuery, Response>
    {
        private readonly IObservationCategory _context = context;

        public async Task<Response> Handle(GetObservationCategoryListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetObservationCategory_ObservationCategoryListProfile(request.Request);
            return result;
        }
    }
}
