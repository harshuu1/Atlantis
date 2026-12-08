using MediatR;
using Interfaces;
using Entities.Models.OperationalSite;
using Application.Modules.OperationalSite.Queries;

namespace Application.Modules.OperationalSite.Handlers
{
    public class GetAllOperationalSitesHandler(IOperationalSite context, IFieldPermission fieldPermission) : IRequestHandler<GetAllOperationalSitesQuery, IEnumerable<OperationalSiteModel>>
    {
        private readonly IOperationalSite _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<OperationalSiteModel>> Handle(GetAllOperationalSitesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllOperationalSite()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "OperationalSite");
            return items;
        }
    }
}
