using MediatR;
using Interfaces;
using Application.Modules.ChangeManagement.Queries;
using Entities.Models.Response;

namespace Application.Modules.ChangeManagement.Handlers
{
    public class GetChangeManagementHandler(IChangeManagement context) : IRequestHandler<GetChangeManagementQuery, Response>
    {
        private readonly IChangeManagement _context = context;

        public async Task<Response> Handle(GetChangeManagementQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetChangeManagement(request.Request);
            return result;
        }
    }
}
