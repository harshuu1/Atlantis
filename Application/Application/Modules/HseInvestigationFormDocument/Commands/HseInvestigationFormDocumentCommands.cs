using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.HseInvestigationFormDocument;

namespace Application.Modules.HseInvestigationFormDocument.Commands
{
    public static class HseInvestigationFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(HseInvestigationFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(HseInvestigationFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
