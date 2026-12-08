using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.ServiceQualityEventFormDocument;

namespace Application.Modules.ServiceQualityEventFormDocument.Commands
{
    public static class ServiceQualityEventFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(ServiceQualityEventFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(ServiceQualityEventFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
