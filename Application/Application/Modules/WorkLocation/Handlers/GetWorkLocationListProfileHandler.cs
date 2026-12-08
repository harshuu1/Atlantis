using MediatR;
using Interfaces;
using Application.Modules.WorkLocation.Queries;
using Entities.Models.Response;

namespace Application.Modules.WorkLocation.Handlers
{
    public class GetWorkLocationListProfileHandler(IWorkLocation context) : IRequestHandler<GetWorkLocationListProfileQuery, Response>
    {
        private readonly IWorkLocation _context = context;

        public async Task<Response> Handle(GetWorkLocationListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetWorkLocation_WorkLocationListProfile(request.Request);
            return result;
        }
    }
}
