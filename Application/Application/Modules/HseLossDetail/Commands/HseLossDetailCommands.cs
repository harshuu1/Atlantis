using Entities.Models.HseLossDetail;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.HseLossDetail.CardView;

namespace Application.Modules.HseLossDetail.Commands
{
     public sealed record CreateHseLossDetailCommand(HseLossDetailModel HseLossDetail) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateHseLossDetailCommand(HseLossDetailModel HseLossDetail) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteHseLossDetailCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateHseLossDetailFormCommand(HseLossDetailCardViewProfileDTO hselossdetail) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateHseLossDetailFormCommand(HseLossDetailCardViewProfileDTO hselossdetail) : IRequest<CreationResponseModel<Int32>>;
}
