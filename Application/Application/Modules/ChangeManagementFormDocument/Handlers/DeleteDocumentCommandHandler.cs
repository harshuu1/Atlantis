using Interfaces;
using MediatR;
using Services;
using static Application.Modules.ChangeManagementFormDocument.Commands.ChangeManagementFormDocumentCommands;

namespace Application.Modules.ChangeManagementFormDocument.Handlers
{
    public class DeleteDocumentHandler(IChangeManagementFormDocument repository, FileService fileService) : IRequestHandler<DeleteDocumentCommand, bool>
    {
        private readonly IChangeManagementFormDocument _repository = repository;
        private readonly FileService _fileService = fileService;

        public async Task<bool> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
        {
            var document = await _repository.GetById(request.Id);
            if (document == null)
                return false;

            _fileService.DeleteFile("Documents", document.FileName);
            return await _repository.Delete(request.Id);
        }
    }
}
