using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.HseSafetyAlertFormDocument;

namespace Application.Modules.HseSafetyAlertFormDocument.Commands
{
    public static class HseSafetyAlertFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(HseSafetyAlertFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(HseSafetyAlertFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
