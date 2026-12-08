using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.ControlledLibraryDocFormDocument;

namespace Application.Modules.ControlledLibraryDocFormDocument.Commands
{
    public static class ControlledLibraryDocFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(ControlledLibraryDocFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(ControlledLibraryDocFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
