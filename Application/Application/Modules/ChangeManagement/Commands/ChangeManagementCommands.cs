using Entities.Models.ChangeManagement;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ChangeManagement.CardView;

namespace Application.Modules.ChangeManagement.Commands
{
     public sealed record CreateChangeManagementCommand(ChangeManagementModel ChangeManagement) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateChangeManagementCommand(ChangeManagementModel ChangeManagement) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteChangeManagementCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateChangeManagementFormCommand(ChangeManagementCardViewProfileDTO changemanagement) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateChangeManagementFormCommand(ChangeManagementCardViewProfileDTO changemanagement) : IRequest<CreationResponseModel<Int32>>;
}
