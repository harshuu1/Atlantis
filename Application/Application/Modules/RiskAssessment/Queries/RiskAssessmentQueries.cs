using DTOs.RiskAssessment;
using Entities.Models.RiskAssessment;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.RiskAssessment.Queries
{
     public sealed record GetAllRiskAssessmentsQuery() : IRequest<IEnumerable<RiskAssessmentModel>>;
     public sealed record GetRiskAssessmentByIdQuery(Int32 Id) : IRequest<RiskAssessmentModel?>;
     public sealed record GetRiskAssessmentQuery(Request Request) : IRequest<Response>;
     public sealed record GetRiskAssessmentListProfileQuery(Request Request) : IRequest<Response>;
}
