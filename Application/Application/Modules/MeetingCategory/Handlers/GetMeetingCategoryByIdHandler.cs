using MediatR;
using Interfaces;
using DTOs.MeetingCategory;
using Application.Modules.MeetingCategory.Queries;
using Entities.Models.MeetingCategory;

namespace Application.Modules.MeetingCategory.Handlers
{
    public class GetMeetingCategoryByIdHandler(IMeetingCategory context, IFieldPermission fieldPermission) : IRequestHandler<GetMeetingCategoryByIdQuery, MeetingCategoryModel?>
    {
        private readonly IMeetingCategory _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<MeetingCategoryModel?> Handle(GetMeetingCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetMeetingCategoryById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "MeetingCategory");
            return item;
        }
    }
}
