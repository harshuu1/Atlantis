using MediatR;
using Interfaces;
using DTOs.ChecklistResponse;
using Application.Modules.ChecklistResponse.Queries;
using Entities.Models.ChecklistResponse;

namespace Application.Modules.ChecklistResponse.Handlers
{
    public class GetChecklistResponseByIdHandler(IChecklistResponse context, IFieldPermission fieldPermission) : IRequestHandler<GetChecklistResponseByIdQuery, ChecklistResponseModel?>
    {
        private readonly IChecklistResponse _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ChecklistResponseModel?> Handle(GetChecklistResponseByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetChecklistResponseById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ChecklistResponse");
            return item;
        }
    }
}
