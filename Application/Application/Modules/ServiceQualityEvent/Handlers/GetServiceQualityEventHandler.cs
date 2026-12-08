using MediatR;
using Interfaces;
using Application.Modules.ServiceQualityEvent.Queries;
using Entities.Models.Response;

namespace Application.Modules.ServiceQualityEvent.Handlers
{
    public class GetServiceQualityEventHandler(IServiceQualityEvent context) : IRequestHandler<GetServiceQualityEventQuery, Response>
    {
        private readonly IServiceQualityEvent _context = context;

        public async Task<Response> Handle(GetServiceQualityEventQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetServiceQualityEvent(request.Request);
            return result;
        }
    }
}
