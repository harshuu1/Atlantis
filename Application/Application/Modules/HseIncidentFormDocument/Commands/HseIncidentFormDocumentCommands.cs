using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.HseIncidentFormDocument;

namespace Application.Modules.HseIncidentFormDocument.Commands
{
    public static class HseIncidentFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(HseIncidentFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(HseIncidentFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
