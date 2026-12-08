using MediatR;
using Interfaces;
using Application.Modules.HseLossDetail.Queries;
using Entities.Models.Response;

namespace Application.Modules.HseLossDetail.Handlers
{
    public class GetHseLossDetailListProfileHandler(IHseLossDetail context) : IRequestHandler<GetHseLossDetailListProfileQuery, Response>
    {
        private readonly IHseLossDetail _context = context;

        public async Task<Response> Handle(GetHseLossDetailListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetHseLossDetail_HseLossDetailListProfile(request.Request);
            return result;
        }
    }
}
