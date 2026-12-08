using DTOs.CoshhAssessment;
using Entities.Models.CoshhAssessment;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.CoshhAssessment.Queries
{
     public sealed record GetAllCoshhAssessmentsQuery() : IRequest<IEnumerable<CoshhAssessmentModel>>;
     public sealed record GetCoshhAssessmentByIdQuery(Int32 Id) : IRequest<CoshhAssessmentModel?>;
     public sealed record GetCoshhAssessmentQuery(Request Request) : IRequest<Response>;
     public sealed record GetCoshhAssessmentListProfileQuery(Request Request) : IRequest<Response>;
}
