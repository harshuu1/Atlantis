using MediatR;
using Interfaces;
using DTOs.ControlledLibraryDoc;
using Application.Modules.ControlledLibraryDoc.Queries;
using Entities.Models.ControlledLibraryDoc;

namespace Application.Modules.ControlledLibraryDoc.Handlers
{
    public class GetControlledLibraryDocByIdHandler(IControlledLibraryDoc context, IFieldPermission fieldPermission) : IRequestHandler<GetControlledLibraryDocByIdQuery, ControlledLibraryDocModel?>
    {
        private readonly IControlledLibraryDoc _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ControlledLibraryDocModel?> Handle(GetControlledLibraryDocByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetControlledLibraryDocById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ControlledLibraryDoc");
            return item;
        }
    }
}
