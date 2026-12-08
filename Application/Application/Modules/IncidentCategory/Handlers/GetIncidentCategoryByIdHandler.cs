using MediatR;
using Interfaces;
using DTOs.IncidentCategory;
using Application.Modules.IncidentCategory.Queries;
using Entities.Models.IncidentCategory;

namespace Application.Modules.IncidentCategory.Handlers
{
    public class GetIncidentCategoryByIdHandler(IIncidentCategory context, IFieldPermission fieldPermission) : IRequestHandler<GetIncidentCategoryByIdQuery, IncidentCategoryModel?>
    {
        private readonly IIncidentCategory _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IncidentCategoryModel?> Handle(GetIncidentCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetIncidentCategoryById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "IncidentCategory");
            return item;
        }
    }
}
