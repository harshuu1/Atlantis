using MediatR;
using Interfaces;
using Application.Modules.WorkLocation.Queries;
using Entities.Models.Response;

namespace Application.Modules.WorkLocation.Handlers
{
    public class GetWorkLocationHandler(IWorkLocation context) : IRequestHandler<GetWorkLocationQuery, Response>
    {
        private readonly IWorkLocation _context = context;

        public async Task<Response> Handle(GetWorkLocationQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetWorkLocation(request.Request);
            return result;
        }
    }
}
