using MediatR;
using Interfaces;
using DTOs.CoshhAssessment;
using Application.Modules.CoshhAssessment.Queries;
using Entities.Models.CoshhAssessment;

namespace Application.Modules.CoshhAssessment.Handlers
{
    public class GetCoshhAssessmentByIdHandler(ICoshhAssessment context, IFieldPermission fieldPermission) : IRequestHandler<GetCoshhAssessmentByIdQuery, CoshhAssessmentModel?>
    {
        private readonly ICoshhAssessment _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<CoshhAssessmentModel?> Handle(GetCoshhAssessmentByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetCoshhAssessmentById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "CoshhAssessment");
            return item;
        }
    }
}
