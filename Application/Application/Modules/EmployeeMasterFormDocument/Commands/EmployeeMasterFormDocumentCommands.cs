using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.EmployeeMasterFormDocument;

namespace Application.Modules.EmployeeMasterFormDocument.Commands
{
    public static class EmployeeMasterFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(EmployeeMasterFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(EmployeeMasterFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
