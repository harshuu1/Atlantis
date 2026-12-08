using MediatR;
using Interfaces;
using Entities.Models.PermitToWork;
using Application.Modules.PermitToWork.Queries;

namespace Application.Modules.PermitToWork.Handlers
{
    public class GetAllPermitToWorksHandler(IPermitToWork context, IFieldPermission fieldPermission) : IRequestHandler<GetAllPermitToWorksQuery, IEnumerable<PermitToWorkModel>>
    {
        private readonly IPermitToWork _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<PermitToWorkModel>> Handle(GetAllPermitToWorksQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllPermitToWork()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "PermitToWork");
            return items;
        }
    }
}
