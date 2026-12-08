using MediatR;
using Interfaces;
using Entities.Models.RiskAssessment;
using Application.Modules.RiskAssessment.Queries;

namespace Application.Modules.RiskAssessment.Handlers
{
    public class GetAllRiskAssessmentsHandler(IRiskAssessment context, IFieldPermission fieldPermission) : IRequestHandler<GetAllRiskAssessmentsQuery, IEnumerable<RiskAssessmentModel>>
    {
        private readonly IRiskAssessment _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<RiskAssessmentModel>> Handle(GetAllRiskAssessmentsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllRiskAssessment()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "RiskAssessment");
            return items;
        }
    }
}
