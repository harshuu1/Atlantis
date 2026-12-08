using Entities.Models.CoshhAssessment;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.CoshhAssessment.CardView;

namespace Application.Modules.CoshhAssessment.Commands
{
     public sealed record CreateCoshhAssessmentCommand(CoshhAssessmentModel CoshhAssessment) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateCoshhAssessmentCommand(CoshhAssessmentModel CoshhAssessment) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteCoshhAssessmentCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateCoshhAssessmentFormCommand(CoshhAssessmentCardViewProfileDTO coshhassessment) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateCoshhAssessmentFormCommand(CoshhAssessmentCardViewProfileDTO coshhassessment) : IRequest<CreationResponseModel<Int32>>;
}
