using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.SafeTrackObservationFormDocument;

namespace Application.Modules.SafeTrackObservationFormDocument.Commands
{
    public static class SafeTrackObservationFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(SafeTrackObservationFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(SafeTrackObservationFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
