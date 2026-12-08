using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.ComplianceExecutionFormDocument;

namespace Application.Modules.ComplianceExecutionFormDocument.Commands
{
    public static class ComplianceExecutionFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(ComplianceExecutionFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(ComplianceExecutionFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
