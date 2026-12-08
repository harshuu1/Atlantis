using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.ActionItemFormDocument;

namespace Application.Modules.ActionItemFormDocument.Commands
{
    public static class ActionItemFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(ActionItemFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(ActionItemFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
