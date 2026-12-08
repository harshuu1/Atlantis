using DTOs.FitToWorkRecord;
using Entities.Models.FitToWorkRecord;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.FitToWorkRecord.Queries
{
     public sealed record GetAllFitToWorkRecordsQuery() : IRequest<IEnumerable<FitToWorkRecordModel>>;
     public sealed record GetFitToWorkRecordByIdQuery(Int32 Id) : IRequest<FitToWorkRecordModel?>;
     public sealed record GetFitToWorkRecordQuery(Request Request) : IRequest<Response>;
     public sealed record GetFitToWorkRecordListProfileQuery(Request Request) : IRequest<Response>;
}
