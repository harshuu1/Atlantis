using MediatR;
using Interfaces;
using Entities.Models.MeetingCategory;
using Application.Modules.MeetingCategory.Queries;

namespace Application.Modules.MeetingCategory.Handlers
{
    public class GetAllMeetingCategorysHandler(IMeetingCategory context, IFieldPermission fieldPermission) : IRequestHandler<GetAllMeetingCategorysQuery, IEnumerable<MeetingCategoryModel>>
    {
        private readonly IMeetingCategory _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<MeetingCategoryModel>> Handle(GetAllMeetingCategorysQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllMeetingCategory()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "MeetingCategory");
            return items;
        }
    }
}
