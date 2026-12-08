using MediatR;
using Interfaces;
using Entities.Models.ChecklistResponse;
using Application.Modules.ChecklistResponse.Queries;

namespace Application.Modules.ChecklistResponse.Handlers
{
    public class GetAllChecklistResponsesHandler(IChecklistResponse context, IFieldPermission fieldPermission) : IRequestHandler<GetAllChecklistResponsesQuery, IEnumerable<ChecklistResponseModel>>
    {
        private readonly IChecklistResponse _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ChecklistResponseModel>> Handle(GetAllChecklistResponsesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllChecklistResponse()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ChecklistResponse");
            return items;
        }
    }
}
