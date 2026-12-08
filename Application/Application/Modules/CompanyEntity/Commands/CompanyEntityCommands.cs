using Entities.Models.CompanyEntity;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.CompanyEntity.CardView;

namespace Application.Modules.CompanyEntity.Commands
{
     public sealed record CreateCompanyEntityCommand(CompanyEntityModel CompanyEntity) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateCompanyEntityCommand(CompanyEntityModel CompanyEntity) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteCompanyEntityCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateCompanyEntityFormCommand(CompanyEntityCardViewProfileDTO companyentity) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateCompanyEntityFormCommand(CompanyEntityCardViewProfileDTO companyentity) : IRequest<CreationResponseModel<Int32>>;
}
