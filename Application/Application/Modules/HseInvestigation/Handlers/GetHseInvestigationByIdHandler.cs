using MediatR;
using Interfaces;
using DTOs.HseInvestigation;
using Application.Modules.HseInvestigation.Queries;
using Entities.Models.HseInvestigation;

namespace Application.Modules.HseInvestigation.Handlers
{
    public class GetHseInvestigationByIdHandler(IHseInvestigation context, IFieldPermission fieldPermission) : IRequestHandler<GetHseInvestigationByIdQuery, HseInvestigationModel?>
    {
        private readonly IHseInvestigation _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<HseInvestigationModel?> Handle(GetHseInvestigationByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetHseInvestigationById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "HseInvestigation");
            return item;
        }
    }
}
