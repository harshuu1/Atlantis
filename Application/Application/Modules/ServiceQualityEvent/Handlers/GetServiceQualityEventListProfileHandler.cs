using MediatR;
using Interfaces;
using Application.Modules.ServiceQualityEvent.Queries;
using Entities.Models.Response;

namespace Application.Modules.ServiceQualityEvent.Handlers
{
    public class GetServiceQualityEventListProfileHandler(IServiceQualityEvent context) : IRequestHandler<GetServiceQualityEventListProfileQuery, Response>
    {
        private readonly IServiceQualityEvent _context = context;

        public async Task<Response> Handle(GetServiceQualityEventListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetServiceQualityEvent_ServiceQualityEventListProfile(request.Request);
            return result;
        }
    }
}
