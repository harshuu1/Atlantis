using MediatR;
using Interfaces;
using Application.Modules.ChecklistResponse.Queries;
using Entities.Models.Response;

namespace Application.Modules.ChecklistResponse.Handlers
{
    public class GetChecklistResponseListProfileHandler(IChecklistResponse context) : IRequestHandler<GetChecklistResponseListProfileQuery, Response>
    {
        private readonly IChecklistResponse _context = context;

        public async Task<Response> Handle(GetChecklistResponseListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetChecklistResponse_ChecklistResponseListProfile(request.Request);
            return result;
        }
    }
}
