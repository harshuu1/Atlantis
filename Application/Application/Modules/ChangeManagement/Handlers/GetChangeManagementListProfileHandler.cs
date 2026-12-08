using MediatR;
using Interfaces;
using Application.Modules.ChangeManagement.Queries;
using Entities.Models.Response;

namespace Application.Modules.ChangeManagement.Handlers
{
    public class GetChangeManagementListProfileHandler(IChangeManagement context) : IRequestHandler<GetChangeManagementListProfileQuery, Response>
    {
        private readonly IChangeManagement _context = context;

        public async Task<Response> Handle(GetChangeManagementListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetChangeManagement_ChangeManagementListProfile(request.Request);
            return result;
        }
    }
}
