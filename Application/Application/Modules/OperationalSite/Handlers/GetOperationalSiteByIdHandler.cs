using MediatR;
using Interfaces;
using DTOs.OperationalSite;
using Application.Modules.OperationalSite.Queries;
using Entities.Models.OperationalSite;

namespace Application.Modules.OperationalSite.Handlers
{
    public class GetOperationalSiteByIdHandler(IOperationalSite context, IFieldPermission fieldPermission) : IRequestHandler<GetOperationalSiteByIdQuery, OperationalSiteModel?>
    {
        private readonly IOperationalSite _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<OperationalSiteModel?> Handle(GetOperationalSiteByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetOperationalSiteById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "OperationalSite");
            return item;
        }
    }
}
