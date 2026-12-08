using MediatR;
using Interfaces;
using Entities.Models.ServiceQualityEvent;
using Application.Modules.ServiceQualityEvent.Queries;

namespace Application.Modules.ServiceQualityEvent.Handlers
{
    public class GetAllServiceQualityEventsHandler(IServiceQualityEvent context, IFieldPermission fieldPermission) : IRequestHandler<GetAllServiceQualityEventsQuery, IEnumerable<ServiceQualityEventModel>>
    {
        private readonly IServiceQualityEvent _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ServiceQualityEventModel>> Handle(GetAllServiceQualityEventsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllServiceQualityEvent()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ServiceQualityEvent");
            return items;
        }
    }
}
