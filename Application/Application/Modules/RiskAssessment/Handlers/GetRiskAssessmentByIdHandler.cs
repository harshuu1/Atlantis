using MediatR;
using Interfaces;
using DTOs.RiskAssessment;
using Application.Modules.RiskAssessment.Queries;
using Entities.Models.RiskAssessment;

namespace Application.Modules.RiskAssessment.Handlers
{
    public class GetRiskAssessmentByIdHandler(IRiskAssessment context, IFieldPermission fieldPermission) : IRequestHandler<GetRiskAssessmentByIdQuery, RiskAssessmentModel?>
    {
        private readonly IRiskAssessment _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<RiskAssessmentModel?> Handle(GetRiskAssessmentByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetRiskAssessmentById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "RiskAssessment");
            return item;
        }
    }
}
