using MediatR;
using Interfaces;
using Application.Modules.HseLossDetail.Queries;
using Entities.Models.Response;

namespace Application.Modules.HseLossDetail.Handlers
{
    public class GetHseLossDetailHandler(IHseLossDetail context) : IRequestHandler<GetHseLossDetailQuery, Response>
    {
        private readonly IHseLossDetail _context = context;

        public async Task<Response> Handle(GetHseLossDetailQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetHseLossDetail(request.Request);
            return result;
        }
    }
}
