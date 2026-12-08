using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.SafetyMeetingFormDocument;

namespace Application.Modules.SafetyMeetingFormDocument.Commands
{
    public static class SafetyMeetingFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(SafetyMeetingFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(SafetyMeetingFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
