using MediatR;
using Interfaces;
using DTOs.BusinessUnit;
using Application.Modules.BusinessUnit.Queries;
using Entities.Models.BusinessUnit;

namespace Application.Modules.BusinessUnit.Handlers
{
    public class GetBusinessUnitByIdHandler(IBusinessUnit context, IFieldPermission fieldPermission) : IRequestHandler<GetBusinessUnitByIdQuery, BusinessUnitModel?>
    {
        private readonly IBusinessUnit _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<BusinessUnitModel?> Handle(GetBusinessUnitByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetBusinessUnitById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "BusinessUnit");
            return item;
        }
    }
}
