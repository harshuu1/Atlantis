using MediatR;
using Interfaces;
using Application.Modules.ControlledLibraryDoc.Queries;
using Entities.Models.Response;

namespace Application.Modules.ControlledLibraryDoc.Handlers
{
    public class GetControlledLibraryDocHandler(IControlledLibraryDoc context) : IRequestHandler<GetControlledLibraryDocQuery, Response>
    {
        private readonly IControlledLibraryDoc _context = context;

        public async Task<Response> Handle(GetControlledLibraryDocQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetControlledLibraryDoc(request.Request);
            return result;
        }
    }
}
