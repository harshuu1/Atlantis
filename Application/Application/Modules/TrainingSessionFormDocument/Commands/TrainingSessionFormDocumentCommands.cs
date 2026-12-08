using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.TrainingSessionFormDocument;

namespace Application.Modules.TrainingSessionFormDocument.Commands
{
    public static class TrainingSessionFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(TrainingSessionFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(TrainingSessionFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
