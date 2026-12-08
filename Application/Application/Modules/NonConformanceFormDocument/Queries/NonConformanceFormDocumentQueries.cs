using Entities.Models.NonConformance;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using DTOs.NonConformanceFormDocument;

namespace Application.Modules.NonConformanceFormDocument.Queries
{
    public class NonConformanceFormDocumentQueries
    {
        // Retrieves all documents based on the provided request and form identifier.
        public sealed record GetDocumentsQuery(Request Request, int id) : IRequest<Response>;

        // Retrieves a single document record by its unique identifier.
        public sealed record GetDocumentByIdQuery(int Id) : IRequest<NonConformanceFormDocumentDTO?>;
    }
}
