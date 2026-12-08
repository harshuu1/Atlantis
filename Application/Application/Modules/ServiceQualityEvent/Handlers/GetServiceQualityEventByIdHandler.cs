using MediatR;
using Interfaces;
using DTOs.ServiceQualityEvent;
using Application.Modules.ServiceQualityEvent.Queries;
using Entities.Models.ServiceQualityEvent;

namespace Application.Modules.ServiceQualityEvent.Handlers
{
    public class GetServiceQualityEventByIdHandler(IServiceQualityEvent context, IFieldPermission fieldPermission) : IRequestHandler<GetServiceQualityEventByIdQuery, ServiceQualityEventModel?>
    {
        private readonly IServiceQualityEvent _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ServiceQualityEventModel?> Handle(GetServiceQualityEventByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetServiceQualityEventById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ServiceQualityEvent");
            return item;
        }
    }
}
