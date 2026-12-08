using MediatR;
using Interfaces;
using DTOs.HseSafetyAlert;
using Application.Modules.HseSafetyAlert.Queries;
using Entities.Models.HseSafetyAlert;

namespace Application.Modules.HseSafetyAlert.Handlers
{
    public class GetHseSafetyAlertByIdHandler(IHseSafetyAlert context, IFieldPermission fieldPermission) : IRequestHandler<GetHseSafetyAlertByIdQuery, HseSafetyAlertModel?>
    {
        private readonly IHseSafetyAlert _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<HseSafetyAlertModel?> Handle(GetHseSafetyAlertByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetHseSafetyAlertById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "HseSafetyAlert");
            return item;
        }
    }
}
