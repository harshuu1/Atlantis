using DTOs.ComplianceExecution;
using Entities.Models.ComplianceExecution;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ComplianceExecution.Queries
{
     public sealed record GetAllComplianceExecutionsQuery() : IRequest<IEnumerable<ComplianceExecutionModel>>;
     public sealed record GetComplianceExecutionByIdQuery(Int32 Id) : IRequest<ComplianceExecutionModel?>;
     public sealed record GetComplianceExecutionQuery(Request Request) : IRequest<Response>;
     public sealed record GetComplianceExecutionListProfileQuery(Request Request) : IRequest<Response>;
}
