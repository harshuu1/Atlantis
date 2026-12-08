using MediatR;
using Interfaces;
using Entities.Models.ChangeManagement;
using Application.Modules.ChangeManagement.Queries;

namespace Application.Modules.ChangeManagement.Handlers
{
    public class GetAllChangeManagementsHandler(IChangeManagement context, IFieldPermission fieldPermission) : IRequestHandler<GetAllChangeManagementsQuery, IEnumerable<ChangeManagementModel>>
    {
        private readonly IChangeManagement _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ChangeManagementModel>> Handle(GetAllChangeManagementsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllChangeManagement()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ChangeManagement");
            return items;
        }
    }
}
