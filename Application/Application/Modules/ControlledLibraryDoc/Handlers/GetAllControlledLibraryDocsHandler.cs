using MediatR;
using Interfaces;
using Entities.Models.ControlledLibraryDoc;
using Application.Modules.ControlledLibraryDoc.Queries;

namespace Application.Modules.ControlledLibraryDoc.Handlers
{
    public class GetAllControlledLibraryDocsHandler(IControlledLibraryDoc context, IFieldPermission fieldPermission) : IRequestHandler<GetAllControlledLibraryDocsQuery, IEnumerable<ControlledLibraryDocModel>>
    {
        private readonly IControlledLibraryDoc _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ControlledLibraryDocModel>> Handle(GetAllControlledLibraryDocsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllControlledLibraryDoc()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ControlledLibraryDoc");
            return items;
        }
    }
}
