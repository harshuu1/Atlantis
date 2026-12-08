using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.PermitToWorkFormDocument;

namespace Application.Modules.PermitToWorkFormDocument.Commands
{
    public static class PermitToWorkFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(PermitToWorkFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(PermitToWorkFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
