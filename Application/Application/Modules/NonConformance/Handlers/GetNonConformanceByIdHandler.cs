using MediatR;
using Interfaces;
using DTOs.NonConformance;
using Application.Modules.NonConformance.Queries;
using Entities.Models.NonConformance;

namespace Application.Modules.NonConformance.Handlers
{
    public class GetNonConformanceByIdHandler(INonConformance context, IFieldPermission fieldPermission) : IRequestHandler<GetNonConformanceByIdQuery, NonConformanceModel?>
    {
        private readonly INonConformance _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<NonConformanceModel?> Handle(GetNonConformanceByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetNonConformanceById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "NonConformance");
            return item;
        }
    }
}
