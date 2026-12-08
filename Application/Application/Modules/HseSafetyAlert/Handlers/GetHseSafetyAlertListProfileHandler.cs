using MediatR;
using Interfaces;
using Application.Modules.HseSafetyAlert.Queries;
using Entities.Models.Response;

namespace Application.Modules.HseSafetyAlert.Handlers
{
    public class GetHseSafetyAlertListProfileHandler(IHseSafetyAlert context) : IRequestHandler<GetHseSafetyAlertListProfileQuery, Response>
    {
        private readonly IHseSafetyAlert _context = context;

        public async Task<Response> Handle(GetHseSafetyAlertListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetHseSafetyAlert_HseSafetyAlertListProfile(request.Request);
            return result;
        }
    }
}
