using Entities.Models.MedicalClinicLog;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.MedicalClinicLog.CardView;

namespace Application.Modules.MedicalClinicLog.Commands
{
     public sealed record CreateMedicalClinicLogCommand(MedicalClinicLogModel MedicalClinicLog) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateMedicalClinicLogCommand(MedicalClinicLogModel MedicalClinicLog) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteMedicalClinicLogCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateMedicalClinicLogFormCommand(MedicalClinicLogCardViewProfileDTO medicalcliniclog) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateMedicalClinicLogFormCommand(MedicalClinicLogCardViewProfileDTO medicalcliniclog) : IRequest<CreationResponseModel<Int32>>;
}
