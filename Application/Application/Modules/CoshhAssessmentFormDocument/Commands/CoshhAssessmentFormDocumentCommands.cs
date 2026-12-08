using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.CoshhAssessmentFormDocument;

namespace Application.Modules.CoshhAssessmentFormDocument.Commands
{
    public static class CoshhAssessmentFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(CoshhAssessmentFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(CoshhAssessmentFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
