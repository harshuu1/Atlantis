using MediatR;
using Interfaces;
using Entities.Models.BusinessUnit;
using Application.Modules.BusinessUnit.Queries;

namespace Application.Modules.BusinessUnit.Handlers
{
    public class GetAllBusinessUnitsHandler(IBusinessUnit context, IFieldPermission fieldPermission) : IRequestHandler<GetAllBusinessUnitsQuery, IEnumerable<BusinessUnitModel>>
    {
        private readonly IBusinessUnit _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<BusinessUnitModel>> Handle(GetAllBusinessUnitsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllBusinessUnit()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "BusinessUnit");
            return items;
        }
    }
}
