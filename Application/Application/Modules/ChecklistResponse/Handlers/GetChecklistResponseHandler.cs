using MediatR;
using Interfaces;
using Application.Modules.ChecklistResponse.Queries;
using Entities.Models.Response;

namespace Application.Modules.ChecklistResponse.Handlers
{
    public class GetChecklistResponseHandler(IChecklistResponse context) : IRequestHandler<GetChecklistResponseQuery, Response>
    {
        private readonly IChecklistResponse _context = context;

        public async Task<Response> Handle(GetChecklistResponseQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetChecklistResponse(request.Request);
            return result;
        }
    }
}
