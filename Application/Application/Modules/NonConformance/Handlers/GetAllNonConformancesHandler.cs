using MediatR;
using Interfaces;
using Entities.Models.NonConformance;
using Application.Modules.NonConformance.Queries;

namespace Application.Modules.NonConformance.Handlers
{
    public class GetAllNonConformancesHandler(INonConformance context, IFieldPermission fieldPermission) : IRequestHandler<GetAllNonConformancesQuery, IEnumerable<NonConformanceModel>>
    {
        private readonly INonConformance _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<NonConformanceModel>> Handle(GetAllNonConformancesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllNonConformance()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "NonConformance");
            return items;
        }
    }
}
