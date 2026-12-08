using MediatR;
using Interfaces;
using Application.Modules.HseSafetyAlert.Queries;
using Entities.Models.Response;

namespace Application.Modules.HseSafetyAlert.Handlers
{
    public class GetHseSafetyAlertHandler(IHseSafetyAlert context) : IRequestHandler<GetHseSafetyAlertQuery, Response>
    {
        private readonly IHseSafetyAlert _context = context;

        public async Task<Response> Handle(GetHseSafetyAlertQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetHseSafetyAlert(request.Request);
            return result;
        }
    }
}
