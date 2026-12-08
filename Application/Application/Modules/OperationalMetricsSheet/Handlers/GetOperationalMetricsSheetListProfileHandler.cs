using MediatR;
using Interfaces;
using Application.Modules.OperationalMetricsSheet.Queries;
using Entities.Models.Response;

namespace Application.Modules.OperationalMetricsSheet.Handlers
{
    public class GetOperationalMetricsSheetListProfileHandler(IOperationalMetricsSheet context) : IRequestHandler<GetOperationalMetricsSheetListProfileQuery, Response>
    {
        private readonly IOperationalMetricsSheet _context = context;

        public async Task<Response> Handle(GetOperationalMetricsSheetListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetOperationalMetricsSheet_OperationalMetricsSheetListProfile(request.Request);
            return result;
        }
    }
}
