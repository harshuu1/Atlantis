using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.EmployeeCertificationFormDocument;

namespace Application.Modules.EmployeeCertificationFormDocument.Commands
{
    public static class EmployeeCertificationFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(EmployeeCertificationFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(EmployeeCertificationFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
