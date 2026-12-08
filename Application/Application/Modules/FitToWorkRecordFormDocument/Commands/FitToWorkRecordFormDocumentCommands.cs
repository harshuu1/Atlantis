using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.FitToWorkRecordFormDocument;

namespace Application.Modules.FitToWorkRecordFormDocument.Commands
{
    public static class FitToWorkRecordFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(FitToWorkRecordFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(FitToWorkRecordFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
