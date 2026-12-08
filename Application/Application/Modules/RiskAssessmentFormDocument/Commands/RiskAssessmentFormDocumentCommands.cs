using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.RiskAssessmentFormDocument;

namespace Application.Modules.RiskAssessmentFormDocument.Commands
{
    public static class RiskAssessmentFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(RiskAssessmentFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(RiskAssessmentFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
