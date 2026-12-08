using MediatR;
using Interfaces;
using DTOs.RootCauseFactor;
using Application.Modules.RootCauseFactor.Queries;
using Entities.Models.RootCauseFactor;

namespace Application.Modules.RootCauseFactor.Handlers
{
    public class GetRootCauseFactorByIdHandler(IRootCauseFactor context, IFieldPermission fieldPermission) : IRequestHandler<GetRootCauseFactorByIdQuery, RootCauseFactorModel?>
    {
        private readonly IRootCauseFactor _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<RootCauseFactorModel?> Handle(GetRootCauseFactorByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetRootCauseFactorById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "RootCauseFactor");
            return item;
        }
    }
}
