using MediatR;
using Interfaces;
using Entities.Models.CoshhAssessment;
using Application.Modules.CoshhAssessment.Queries;

namespace Application.Modules.CoshhAssessment.Handlers
{
    public class GetAllCoshhAssessmentsHandler(ICoshhAssessment context, IFieldPermission fieldPermission) : IRequestHandler<GetAllCoshhAssessmentsQuery, IEnumerable<CoshhAssessmentModel>>
    {
        private readonly ICoshhAssessment _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<CoshhAssessmentModel>> Handle(GetAllCoshhAssessmentsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllCoshhAssessment()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "CoshhAssessment");
            return items;
        }
    }
}
