using MediatR;
using Interfaces;
using DTOs.CompanyEntity;
using Application.Modules.CompanyEntity.Queries;
using Entities.Models.CompanyEntity;

namespace Application.Modules.CompanyEntity.Handlers
{
    public class GetCompanyEntityByIdHandler(ICompanyEntity context, IFieldPermission fieldPermission) : IRequestHandler<GetCompanyEntityByIdQuery, CompanyEntityModel?>
    {
        private readonly ICompanyEntity _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<CompanyEntityModel?> Handle(GetCompanyEntityByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetCompanyEntityById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "CompanyEntity");
            return item;
        }
    }
}
