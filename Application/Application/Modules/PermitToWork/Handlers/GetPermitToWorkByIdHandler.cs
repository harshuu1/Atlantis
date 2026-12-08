using MediatR;
using Interfaces;
using DTOs.PermitToWork;
using Application.Modules.PermitToWork.Queries;
using Entities.Models.PermitToWork;

namespace Application.Modules.PermitToWork.Handlers
{
    public class GetPermitToWorkByIdHandler(IPermitToWork context, IFieldPermission fieldPermission) : IRequestHandler<GetPermitToWorkByIdQuery, PermitToWorkModel?>
    {
        private readonly IPermitToWork _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<PermitToWorkModel?> Handle(GetPermitToWorkByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetPermitToWorkById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "PermitToWork");
            return item;
        }
    }
}
