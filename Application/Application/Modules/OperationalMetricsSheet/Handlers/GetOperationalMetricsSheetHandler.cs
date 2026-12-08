using MediatR;
using Interfaces;
using Application.Modules.OperationalMetricsSheet.Queries;
using Entities.Models.Response;

namespace Application.Modules.OperationalMetricsSheet.Handlers
{
    public class GetOperationalMetricsSheetHandler(IOperationalMetricsSheet context) : IRequestHandler<GetOperationalMetricsSheetQuery, Response>
    {
        private readonly IOperationalMetricsSheet _context = context;

        public async Task<Response> Handle(GetOperationalMetricsSheetQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetOperationalMetricsSheet(request.Request);
            return result;
        }
    }
}
