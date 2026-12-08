using Entities.Models.ControlledLibraryDoc;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ControlledLibraryDoc.CardView;

namespace Application.Modules.ControlledLibraryDoc.Commands
{
     public sealed record CreateControlledLibraryDocCommand(ControlledLibraryDocModel ControlledLibraryDoc) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateControlledLibraryDocCommand(ControlledLibraryDocModel ControlledLibraryDoc) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteControlledLibraryDocCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateControlledLibraryDocFormCommand(ControlledLibraryDocCardViewProfileDTO controlledlibrarydoc) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateControlledLibraryDocFormCommand(ControlledLibraryDocCardViewProfileDTO controlledlibrarydoc) : IRequest<CreationResponseModel<Int32>>;
}
