using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.NonConformanceFormDocument;

namespace Application.Modules.NonConformanceFormDocument.Commands
{
    public static class NonConformanceFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(NonConformanceFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(NonConformanceFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
