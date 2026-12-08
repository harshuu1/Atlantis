using Interfaces;
using MediatR;
using static Application.Modules.MedicalClinicLogFormDocument.Queries.MedicalClinicLogFormDocumentQueries;
using DTOs.MedicalClinicLogFormDocument;

namespace Application.Modules.MedicalClinicLogFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IMedicalClinicLogFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, MedicalClinicLogFormDocumentDTO?>
    {
        private readonly IMedicalClinicLogFormDocument _repo = repo;

        public async Task<MedicalClinicLogFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
