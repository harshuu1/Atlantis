using MediatR;
using Interfaces;
using DTOs.HseLossDetail;
using Application.Modules.HseLossDetail.Queries;
using Entities.Models.HseLossDetail;

namespace Application.Modules.HseLossDetail.Handlers
{
    public class GetHseLossDetailByIdHandler(IHseLossDetail context, IFieldPermission fieldPermission) : IRequestHandler<GetHseLossDetailByIdQuery, HseLossDetailModel?>
    {
        private readonly IHseLossDetail _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<HseLossDetailModel?> Handle(GetHseLossDetailByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetHseLossDetailById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "HseLossDetail");
            return item;
        }
    }
}
