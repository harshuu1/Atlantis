using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.JourneyPlanFormDocument;

namespace Application.Modules.JourneyPlanFormDocument.Commands
{
    public static class JourneyPlanFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(JourneyPlanFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(JourneyPlanFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
