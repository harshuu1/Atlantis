using MediatR;
using Interfaces;
using Application.Modules.FitToWorkRecord.Queries;
using Entities.Models.Response;

namespace Application.Modules.FitToWorkRecord.Handlers
{
    public class GetFitToWorkRecordHandler(IFitToWorkRecord context) : IRequestHandler<GetFitToWorkRecordQuery, Response>
    {
        private readonly IFitToWorkRecord _context = context;

        public async Task<Response> Handle(GetFitToWorkRecordQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFitToWorkRecord(request.Request);
            return result;
        }
    }
}
