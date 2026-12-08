using DTOs.ComplianceTemplate;
using Entities.Models.ComplianceTemplate;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ComplianceTemplate.Queries
{
     public sealed record GetAllComplianceTemplatesQuery() : IRequest<IEnumerable<ComplianceTemplateModel>>;
     public sealed record GetComplianceTemplateByIdQuery(Int32 Id) : IRequest<ComplianceTemplateModel?>;
     public sealed record GetComplianceTemplateQuery(Request Request) : IRequest<Response>;
     public sealed record GetComplianceTemplateListProfileQuery(Request Request) : IRequest<Response>;
}
