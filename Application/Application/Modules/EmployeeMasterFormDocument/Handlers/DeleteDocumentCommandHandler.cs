using Interfaces;
using MediatR;
using Services;
using static Application.Modules.EmployeeMasterFormDocument.Commands.EmployeeMasterFormDocumentCommands;

namespace Application.Modules.EmployeeMasterFormDocument.Handlers
{
    public class DeleteDocumentHandler(IEmployeeMasterFormDocument repository, FileService fileService) : IRequestHandler<DeleteDocumentCommand, bool>
    {
        private readonly IEmployeeMasterFormDocument _repository = repository;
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
