using MediatR;
using Interfaces;
using Entities.Models.PortalDiscussion;
using Application.Modules.PortalDiscussion.Queries;

namespace Application.Modules.PortalDiscussion.Handlers
{
    public class GetAllPortalDiscussionsHandler(IPortalDiscussion context, IFieldPermission fieldPermission) : IRequestHandler<GetAllPortalDiscussionsQuery, IEnumerable<PortalDiscussionModel>>
    {
        private readonly IPortalDiscussion _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<PortalDiscussionModel>> Handle(GetAllPortalDiscussionsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllPortalDiscussion()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "PortalDiscussion");
            return items;
        }
    }
}
