using MediatR;
using Interfaces;
using Application.Modules.CrewShift.Queries;
using Entities.Models.Response;

namespace Application.Modules.CrewShift.Handlers
{
    public class GetCrewShiftHandler(ICrewShift context) : IRequestHandler<GetCrewShiftQuery, Response>
    {
        private readonly ICrewShift _context = context;

        public async Task<Response> Handle(GetCrewShiftQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetCrewShift(request.Request);
            return result;
        }
    }
}
