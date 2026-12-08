using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.MedicalClinicLogFormDocument.Queries.MedicalClinicLogFormDocumentQueries;

namespace Application.Modules.MedicalClinicLogFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IMedicalClinicLogFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IMedicalClinicLogFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
