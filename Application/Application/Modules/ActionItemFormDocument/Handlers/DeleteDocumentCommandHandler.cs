using Interfaces;
using MediatR;
using Services;
using static Application.Modules.ActionItemFormDocument.Commands.ActionItemFormDocumentCommands;

namespace Application.Modules.ActionItemFormDocument.Handlers
{
    public class DeleteDocumentHandler(IActionItemFormDocument repository, FileService fileService) : IRequestHandler<DeleteDocumentCommand, bool>
    {
        private readonly IActionItemFormDocument _repository = repository;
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
