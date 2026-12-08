using Entities.Models.FoodSafetyIncident;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using DTOs.FoodSafetyIncidentFormDocument;

namespace Application.Modules.FoodSafetyIncidentFormDocument.Queries
{
    public class FoodSafetyIncidentFormDocumentQueries
    {
        // Retrieves all documents based on the provided request and form identifier.
        public sealed record GetDocumentsQuery(Request Request, int id) : IRequest<Response>;

        // Retrieves a single document record by its unique identifier.
        public sealed record GetDocumentByIdQuery(int Id) : IRequest<FoodSafetyIncidentFormDocumentDTO?>;
    }
}
