using Interfaces;
using MediatR;
using static Application.Modules.FoodSafetyIncidentFormDocument.Queries.FoodSafetyIncidentFormDocumentQueries;
using DTOs.FoodSafetyIncidentFormDocument;

namespace Application.Modules.FoodSafetyIncidentFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IFoodSafetyIncidentFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, FoodSafetyIncidentFormDocumentDTO?>
    {
        private readonly IFoodSafetyIncidentFormDocument _repo = repo;

        public async Task<FoodSafetyIncidentFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
