using Entities.Models.ComplianceTemplate;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ComplianceTemplate.CardView;

namespace Application.Modules.ComplianceTemplate.Commands
{
     public sealed record CreateComplianceTemplateCommand(ComplianceTemplateModel ComplianceTemplate) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateComplianceTemplateCommand(ComplianceTemplateModel ComplianceTemplate) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteComplianceTemplateCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateComplianceTemplateFormCommand(ComplianceTemplateCardViewProfileDTO compliancetemplate) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateComplianceTemplateFormCommand(ComplianceTemplateCardViewProfileDTO compliancetemplate) : IRequest<CreationResponseModel<Int32>>;
}
