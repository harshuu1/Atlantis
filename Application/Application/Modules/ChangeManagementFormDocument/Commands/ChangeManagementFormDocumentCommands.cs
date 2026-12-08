using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.ChangeManagementFormDocument;

namespace Application.Modules.ChangeManagementFormDocument.Commands
{
    public static class ChangeManagementFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(ChangeManagementFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(ChangeManagementFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
