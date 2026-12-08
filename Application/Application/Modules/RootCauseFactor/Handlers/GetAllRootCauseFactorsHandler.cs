using MediatR;
using Interfaces;
using Entities.Models.RootCauseFactor;
using Application.Modules.RootCauseFactor.Queries;

namespace Application.Modules.RootCauseFactor.Handlers
{
    public class GetAllRootCauseFactorsHandler(IRootCauseFactor context, IFieldPermission fieldPermission) : IRequestHandler<GetAllRootCauseFactorsQuery, IEnumerable<RootCauseFactorModel>>
    {
        private readonly IRootCauseFactor _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<RootCauseFactorModel>> Handle(GetAllRootCauseFactorsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllRootCauseFactor()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "RootCauseFactor");
            return items;
        }
    }
}
