using Entities.Models.FitToWorkRecord;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.FitToWorkRecord.CardView;

namespace Application.Modules.FitToWorkRecord.Commands
{
     public sealed record CreateFitToWorkRecordCommand(FitToWorkRecordModel FitToWorkRecord) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFitToWorkRecordCommand(FitToWorkRecordModel FitToWorkRecord) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteFitToWorkRecordCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateFitToWorkRecordFormCommand(FitToWorkRecordCardViewProfileDTO fittoworkrecord) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFitToWorkRecordFormCommand(FitToWorkRecordCardViewProfileDTO fittoworkrecord) : IRequest<CreationResponseModel<Int32>>;
}
