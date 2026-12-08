using MediatR;
using Interfaces;
using Application.Modules.FitToWorkRecord.Queries;
using Entities.Models.Response;

namespace Application.Modules.FitToWorkRecord.Handlers
{
    public class GetFitToWorkRecordListProfileHandler(IFitToWorkRecord context) : IRequestHandler<GetFitToWorkRecordListProfileQuery, Response>
    {
        private readonly IFitToWorkRecord _context = context;

        public async Task<Response> Handle(GetFitToWorkRecordListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFitToWorkRecord_FitToWorkRecordListProfile(request.Request);
            return result;
        }
    }
}
