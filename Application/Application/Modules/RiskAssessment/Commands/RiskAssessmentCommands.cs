using Entities.Models.RiskAssessment;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.RiskAssessment.CardView;

namespace Application.Modules.RiskAssessment.Commands
{
     public sealed record CreateRiskAssessmentCommand(RiskAssessmentModel RiskAssessment) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateRiskAssessmentCommand(RiskAssessmentModel RiskAssessment) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteRiskAssessmentCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateRiskAssessmentFormCommand(RiskAssessmentCardViewProfileDTO riskassessment) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateRiskAssessmentFormCommand(RiskAssessmentCardViewProfileDTO riskassessment) : IRequest<CreationResponseModel<Int32>>;
}
