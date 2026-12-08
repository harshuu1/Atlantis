using MediatR;
using Microsoft.AspNetCore.Mvc;
using DTOs.FoodSafetyIncidentFormDocument;

namespace Application.Modules.FoodSafetyIncidentFormDocument.Commands
{
    public static class FoodSafetyIncidentFormDocumentCommands
    {
        // Create Document
        public sealed record CreateDocumentCommand(FoodSafetyIncidentFormDocumentDTO Document) : IRequest<int>;

        // Update Document
        public sealed record UpdateDocumentCommand(FoodSafetyIncidentFormDocumentDTO Document) : IRequest<bool>;

        // Delete Document
        public sealed record DeleteDocumentCommand(int Id) : IRequest<bool>;
    }
}
