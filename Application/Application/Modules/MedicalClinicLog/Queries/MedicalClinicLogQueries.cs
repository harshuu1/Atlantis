using DTOs.MedicalClinicLog;
using Entities.Models.MedicalClinicLog;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.MedicalClinicLog.Queries
{
     public sealed record GetAllMedicalClinicLogsQuery() : IRequest<IEnumerable<MedicalClinicLogModel>>;
     public sealed record GetMedicalClinicLogByIdQuery(Int32 Id) : IRequest<MedicalClinicLogModel?>;
     public sealed record GetMedicalClinicLogQuery(Request Request) : IRequest<Response>;
     public sealed record GetMedicalClinicLogListProfileQuery(Request Request) : IRequest<Response>;
}
