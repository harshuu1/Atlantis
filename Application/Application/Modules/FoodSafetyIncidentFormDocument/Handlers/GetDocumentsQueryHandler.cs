using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.FoodSafetyIncidentFormDocument.Queries.FoodSafetyIncidentFormDocumentQueries;

namespace Application.Modules.FoodSafetyIncidentFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IFoodSafetyIncidentFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IFoodSafetyIncidentFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
