using MediatR;
using Interfaces;
using DTOs.PortalDiscussion;
using Application.Modules.PortalDiscussion.Queries;
using Entities.Models.PortalDiscussion;

namespace Application.Modules.PortalDiscussion.Handlers
{
    public class GetPortalDiscussionByIdHandler(IPortalDiscussion context, IFieldPermission fieldPermission) : IRequestHandler<GetPortalDiscussionByIdQuery, PortalDiscussionModel?>
    {
        private readonly IPortalDiscussion _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<PortalDiscussionModel?> Handle(GetPortalDiscussionByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetPortalDiscussionById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "PortalDiscussion");
            return item;
        }
    }
}
