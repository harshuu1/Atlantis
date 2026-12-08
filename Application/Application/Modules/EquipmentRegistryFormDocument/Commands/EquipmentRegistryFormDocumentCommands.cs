using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.EquipmentRegistryFormDocument;

namespace Application.Modules.EquipmentRegistryFormDocument.Commands
{
    public static class EquipmentRegistryFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(EquipmentRegistryFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(EquipmentRegistryFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
