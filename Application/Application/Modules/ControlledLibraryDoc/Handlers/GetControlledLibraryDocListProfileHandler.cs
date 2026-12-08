using MediatR;
using Interfaces;
using Application.Modules.ControlledLibraryDoc.Queries;
using Entities.Models.Response;

namespace Application.Modules.ControlledLibraryDoc.Handlers
{
    public class GetControlledLibraryDocListProfileHandler(IControlledLibraryDoc context) : IRequestHandler<GetControlledLibraryDocListProfileQuery, Response>
    {
        private readonly IControlledLibraryDoc _context = context;

        public async Task<Response> Handle(GetControlledLibraryDocListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetControlledLibraryDoc_ControlledLibraryDocListProfile(request.Request);
            return result;
        }
    }
}
