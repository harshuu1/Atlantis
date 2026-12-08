using Entities.Models.ComplianceExecution;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ComplianceExecution.CardView;

namespace Application.Modules.ComplianceExecution.Commands
{
     public sealed record CreateComplianceExecutionCommand(ComplianceExecutionModel ComplianceExecution) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateComplianceExecutionCommand(ComplianceExecutionModel ComplianceExecution) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteComplianceExecutionCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateComplianceExecutionFormCommand(ComplianceExecutionCardViewProfileDTO complianceexecution) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateComplianceExecutionFormCommand(ComplianceExecutionCardViewProfileDTO complianceexecution) : IRequest<CreationResponseModel<Int32>>;
}
