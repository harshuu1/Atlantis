using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.MedicalClinicLogFormDocument;

namespace Application.Modules.MedicalClinicLogFormDocument.Commands
{
    public static class MedicalClinicLogFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(MedicalClinicLogFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(MedicalClinicLogFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
