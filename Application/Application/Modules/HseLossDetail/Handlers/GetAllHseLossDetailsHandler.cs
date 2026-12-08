using MediatR;
using Interfaces;
using Entities.Models.HseLossDetail;
using Application.Modules.HseLossDetail.Queries;

namespace Application.Modules.HseLossDetail.Handlers
{
    public class GetAllHseLossDetailsHandler(IHseLossDetail context, IFieldPermission fieldPermission) : IRequestHandler<GetAllHseLossDetailsQuery, IEnumerable<HseLossDetailModel>>
    {
        private readonly IHseLossDetail _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<HseLossDetailModel>> Handle(GetAllHseLossDetailsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllHseLossDetail()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "HseLossDetail");
            return items;
        }
    }
}
