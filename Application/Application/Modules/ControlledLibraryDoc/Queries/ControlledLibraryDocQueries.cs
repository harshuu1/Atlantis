using DTOs.ControlledLibraryDoc;
using Entities.Models.ControlledLibraryDoc;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ControlledLibraryDoc.Queries
{
     public sealed record GetAllControlledLibraryDocsQuery() : IRequest<IEnumerable<ControlledLibraryDocModel>>;
     public sealed record GetControlledLibraryDocByIdQuery(Int32 Id) : IRequest<ControlledLibraryDocModel?>;
     public sealed record GetControlledLibraryDocQuery(Request Request) : IRequest<Response>;
     public sealed record GetControlledLibraryDocListProfileQuery(Request Request) : IRequest<Response>;
}
