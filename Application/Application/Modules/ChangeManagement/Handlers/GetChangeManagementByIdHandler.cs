using MediatR;
using Interfaces;
using DTOs.ChangeManagement;
using Application.Modules.ChangeManagement.Queries;
using Entities.Models.ChangeManagement;

namespace Application.Modules.ChangeManagement.Handlers
{
    public class GetChangeManagementByIdHandler(IChangeManagement context, IFieldPermission fieldPermission) : IRequestHandler<GetChangeManagementByIdQuery, ChangeManagementModel?>
    {
        private readonly IChangeManagement _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ChangeManagementModel?> Handle(GetChangeManagementByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetChangeManagementById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ChangeManagement");
            return item;
        }
    }
}
