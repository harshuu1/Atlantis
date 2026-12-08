using MediatR;
using Interfaces;
using Application.Modules.CrewShift.Queries;
using Entities.Models.Response;

namespace Application.Modules.CrewShift.Handlers
{
    public class GetCrewShiftListProfileHandler(ICrewShift context) : IRequestHandler<GetCrewShiftListProfileQuery, Response>
    {
        private readonly ICrewShift _context = context;

        public async Task<Response> Handle(GetCrewShiftListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetCrewShift_CrewShiftListProfile(request.Request);
            return result;
        }
    }
}
