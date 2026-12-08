using MediatR;
using Interfaces;
using DTOs.ObservationCategory;
using Application.Modules.ObservationCategory.Queries;
using Entities.Models.ObservationCategory;

namespace Application.Modules.ObservationCategory.Handlers
{
    public class GetObservationCategoryByIdHandler(IObservationCategory context, IFieldPermission fieldPermission) : IRequestHandler<GetObservationCategoryByIdQuery, ObservationCategoryModel?>
    {
        private readonly IObservationCategory _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ObservationCategoryModel?> Handle(GetObservationCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetObservationCategoryById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ObservationCategory");
            return item;
        }
    }
}
