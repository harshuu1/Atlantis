using Entities.Models.OperationalSite;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.OperationalSite.CardView;

namespace Application.Modules.OperationalSite.Commands
{
     public sealed record CreateOperationalSiteCommand(OperationalSiteModel OperationalSite) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateOperationalSiteCommand(OperationalSiteModel OperationalSite) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteOperationalSiteCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateOperationalSiteFormCommand(OperationalSiteCardViewProfileDTO operationalsite) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateOperationalSiteFormCommand(OperationalSiteCardViewProfileDTO operationalsite) : IRequest<CreationResponseModel<Int32>>;
}
